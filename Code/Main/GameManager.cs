using System;
using GA.Common.Godot;
using Godot;
using Hellmower.Data;
using Hellmower.States.Ui;
using Hellmower.Ui;

namespace Hellmower
{
    public partial class GameManager : Singleton<GameManager>
    {
        private SessionData _sessionData = new SessionData();
        private LevelManager _levelManager = null;
        private AudioManager _audioManager = null;
        private UiManager _uiManager = null;
        private SaveManager _saveManager = null;
        private SettingsManager _settingsManager = null;

        private Player _player = null;

        public UiManager UiManager => _uiManager;

        public SettingsManager SettingsManager => _settingsManager;

        public Player Player
        {
            get => _player;
            set => _player = value;
        }

        public Level CurrentLevel;
        public SessionData SessionData
        {
            get => _sessionData;
            private set => _sessionData = value;
        }

        #region Initialization

        protected override void Initialize()
        {
            SignalBus.Instance.RequestGameStartNew += StartNewGame;
            SignalBus.Instance.RequestGameQuit += QuitGame;
            SignalBus.Instance.LevelCleared += OnLevelCleared; // Triggers loading the next level.
            SignalBus.Instance.EntityDeath += OnEntityDeath; // Updates lives and score.

            _levelManager = GetNodeOrNull<LevelManager>("LevelManager");
            _audioManager = GetNodeOrNull<AudioManager>("AudioManager");
            _uiManager = GetNodeOrNull<UiManager>("UiManager");
            _saveManager = GetNodeOrNull<SaveManager>("SaveManager");

            // Load and apply settings.
            _settingsManager = new SettingsManager(
                GD.Load<SettingsData>("res://Data/DefaultSettings.tres")
            );
            var settingsData = _settingsManager.LoadSettingsFromFile(
                Config.FilePathsAndDirectories.SettingsFilePath
            );
            _settingsManager.ApplySettings(settingsData);

            _levelManager.LoadLevel(Config.LevelSettings.MainMenuBackgroundLevel);

            _uiManager.TransitionTo(UiType.MainMenu);
        }

        public override void _ExitTree()
        {
            SignalBus.Instance.RequestGameStartNew -= StartNewGame;
            SignalBus.Instance.RequestGameQuit -= QuitGame;
            SignalBus.Instance.LevelCleared -= OnLevelCleared;
            SignalBus.Instance.EntityDeath -= OnEntityDeath;
        }

        public override void _Input(InputEvent @event)
        {
            if (Input.IsActionJustPressed("pause"))
            {
                // in game
                if (UiManager.CurrentUiState.UiType == UiType.Hud)
                {
                    Pause();
                    UiManager.TransitionTo(UiType.Pause);
                }
                // in pause menu
                else if (UiManager.CurrentUiState.UiType == UiType.Pause)
                {
                    UnPause();
                    UiManager.TransitionToPrevious();
                }
                // else
                else
                {
                    UiManager.TransitionToPrevious();
                }
            }
        }

        #endregion


        #region Handling Signals

        /// <summary>
        /// Handles what happens when an entity dies.
        ///
        /// If the entity was a <see cref="Player"/>, calls the
        /// <see cref="OnPlayerDeath"/> method. If the entity was an
        /// <see cref="Enemy"/>, calls the <see cref="OnEnemyDeath"/> method.
        /// </summary>
        /// <param name="node">The entity that died.</param>
        private void OnEntityDeath(Node node)
        {
            if (node is Player)
            {
                OnPlayerDeath();
            }
            else if (node is Enemy enemy)
            {
                OnEnemyDeath(enemy);
            }
        }

        /// <summary>
        /// Handles what happens when the player dies.
        ///
        /// If lives are greater than 0, decreases the life count. Otherwise,
        /// handles game over sequence.
        /// </summary>
        private void OnPlayerDeath()
        {
            if (_sessionData.CurrentLives > 1)
            {
                DecreaseLives(1);
                CurrentLevel.ResetPlayerToCheckPoint();
            }
            else
            {
                DecreaseScore(SessionData.CurrentScore); // Reset score.
                GameOver();
            }
        }

        /// <summary>
        /// Increases the score.
        /// </summary>
        private void OnEnemyDeath(Enemy enemy)
        {
            // TODO: Read points get from the enemy?
            IncreaseScore(1);
            if (SessionData.CurrentScore == Config.LevelSettings.MaximumScore)
            {
                DecreaseScore(SessionData.CurrentScore); // Reset score.
                IncreaseLives(1);
            }
        }

        /// <summary>
        /// Handles what happens when the player reaches the end of a level.
        /// </summary>
        /// <param name="clearedLevelName">The name of the level that was just cleared.</param>
        private void OnLevelCleared(string clearedLevelName)
        {
            var nextLevelName = Config.LevelSettings.LevelProgressionDict.ContainsKey(
                clearedLevelName
            )
                ? Config.LevelSettings.LevelProgressionDict[clearedLevelName]
                : null;
            _levelManager.CallDeferred(nameof(LevelManager.LoadLevel), nextLevelName);
        }

        #endregion


        #region Handling Levels

        private void StartGame() { }

        /// <summary>
        /// Clears the session data and starts the game using the initial
        /// values defined in <see cref="Config"/>.
        /// </summary>
        public void StartNewGame()
        {
            GD.Print("GameManager - Starting new game...");

            _sessionData = new SessionData();
            var levelName = Config.LevelSettings.InitialLevelName;

            if (!_levelManager.LoadLevel(levelName))
            {
                GD.PrintErr("GameManager - Failed to start new game.");
                return;
            }

            //_player.GlobalPosition = Level.Current.SpawnPosition;
            //_player.IsEnabled = true;

            GD.Print("GameManager - New game started.");
        }

        /// <summary>
        /// Loads the session data from a file and starts the game from the
        /// saved state.
        /// </summary>
        public void LoadSavedGame()
        {
            GD.Print("GameManager - Loading saved game...");

            _sessionData = _saveManager.LoadSessionData();

            if (_sessionData == null)
            {
                GD.PrintErr("GameManager - Failed to load saved game. SESSION_DATA_NULL");
                return;
            }

            var levelName = _sessionData.CurrentLevel.InternalName;
            var loadSuccess = false;

            if (_sessionData.CurrentLevelCleared)
            {
                loadSuccess = _levelManager.LoadNextLevel(levelName);
            }
            else
            {
                loadSuccess = _levelManager.LoadLevel(levelName);
            }

            if (!loadSuccess)
            {
                GD.PrintErr("GameManager - Failed to load saved game.");
                return;
            }

            //_player.GlobalPosition = Level.Current.SpawnPosition;
            //_player.IsEnabled = true;

            GD.Print("GameManager - Game loaded.");
        }

        /// <summary>
        /// Saves the current session data to a file on disk.
        /// </summary>
        public void SaveGame()
        {
            GD.Print("GameManager - Saving game...");

            if (!_saveManager.SaveSessionData(_sessionData))
            {
                GD.PrintErr("GameManager - Failed to save game.");
                return;
            }

            GD.Print("GameManager - Game saved.");
        }

        /// <summary>
        /// Quits the game.
        /// </summary>
        public void QuitGame()
        {
            GD.Print("Quitting game...");
            GetTree().Quit();
        }

        public void Pause()
        {
            GetTree().Paused = true;
            //UiManager.TransitionTo(UiType.Pause);
        }

        public void UnPause()
        {
            GetTree().Paused = false;
            //UiManager.TransitionToPrevious();
        }

        public void ReturnToMainMenu()
        {
            _levelManager.LoadLevel(Config.LevelSettings.MainMenuBackgroundLevel);
            UiManager.TransitionTo(UiType.MainMenu);
            // TODO: Remove level from tree, add bg level, etc.
            // TODO: Implement saving autosaving game.
        }

        public void RetryLevel()
        {
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.GameOver);
            CurrentLevel.ResetLevel();
            SessionData.CurrentLives = Config.LevelSettings.InitialLives;
            UiManager.TransitionTo(UiType.Hud); // TODO: Is this a good place for this?
        }

        public void WinGame()
        {
            UiManager.TransitionTo(UiType.Win);
            // TODO: Implement winning.
        }

        public void GameOver()
        {
            GD.Print("GameManager - Executing game over sequence.");
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.GameOver);
            UiManager.TransitionTo(UiType.GameOver);
        }

        #endregion


        #region Handling session data

        /// <summary>
        /// Increases the number of lives by the given non-negative
        /// <paramref name="amount"/>. If the given <paramref name="amount"/>
        /// is less than 0, the value will be converted to a positive amount.
        /// </summary>
        /// <param name="amount">How many lives should be added.</param>
        public void IncreaseLives(int amount)
        {
            if (amount < 0)
            {
                GD.PrintErr(
                    "GameManager - Cannot increase lives by a negative amount! Converting to positive."
                );
                amount *= -1;
            }

            _sessionData.CurrentLives += amount;
            AudioManager.Instance.Play1upSound();
        }

        /// <summary>
        /// Decreases the number of lives by the given non-negative
        /// <paramref name="amount"/>. If the given <paramref name="amount"/>
        /// is less than 0, the value will be converted to a positive amount.
        /// </summary>
        /// <param name="amount">How many lives should be deducted.</param>
        public void DecreaseLives(int amount)
        {
            if (amount < 0)
            {
                GD.PrintErr(
                    "GameManager - Cannot decrease lives by a negative amount! Converting to positive."
                );
                amount *= -1;
            }

            _sessionData.CurrentLives -= amount;
        }

        /// <summary>
        /// Increases the score by the given non-negative
        /// <paramref name="amount"/>. If the given <paramref name="amount"/>
        /// is less than 0, the value will be converted to a positive amount.
        /// </summary>
        /// <param name="amount">How much the score should be increase.</param>
        public void IncreaseScore(int amount)
        {
            if (amount < 0)
            {
                GD.PrintErr(
                    "GameManager - Cannot increase score by a negative amount! Converting to positive."
                );
                amount *= -1;
            }

            _sessionData.CurrentScore += amount;
        }

        /// <summary>
        /// Decreases the score by the given non-negative
        /// <paramref name="amount"/>. If the given <paramref name="amount"/>
        /// is less than 0, the value will be converted to a positive amount.
        /// </summary>
        /// <param name="amount">How much the score should be decreased.</param>
        public void DecreaseScore(int amount)
        {
            if (amount < 0)
            {
                GD.PrintErr(
                    "GameManager - Cannot decrease score by a negative amount! Converting to positive."
                );
                amount *= -1;
            }

            _sessionData.CurrentScore -= amount;
        }

        public void EnableUpgrade(Config.UpgradeKey upgradeKey)
        {
            _sessionData.CurrentUpgrades[upgradeKey] = true;
        }

        public void DisableUpgrade(Config.UpgradeKey upgradeKey)
        {
            _sessionData.CurrentUpgrades[upgradeKey] = false;
        }

        public void ResetSessionData() { }

        #endregion
    }
}
