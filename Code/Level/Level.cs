// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System;
using System.Collections.Generic;
using Godot;
using Hellmower.States.Ui;

namespace Hellmower
{
    /// <summary>
    /// Manages the internal logic within the level. Expects that every level that is loaded is instantiated as a new
    /// object. Has option to load the level without any gameplay content to create cutscenes etc.
    /// </summary>
    public partial class Level : Node2D
    {
        /// <summary>
        /// Display name for this level, visible in HUD.
        /// </summary>
        [Export]
        public string DisplayName { get; private set; } = "LevelDisplayNamePlaceholder";

        [Export]
        public Config.StageThemeMusic StageThemeMusic;

        /// <summary>
        /// The name of the level file without the .tscn extension. For example,
        /// if the level's scene file is <c>Level1.tscn</c>, returns <c>Level1</c>.
        /// </summary>
        public string InternalName { get; private set; } = "not_specified";

        private PackedScene _playerScene;
        private Player _player;
        public CameraControl Camera { get; private set; }

        private Vector2 _playerStartingPoint = new Vector2();
        private Vector2 _playerSpawnPoint = new Vector2();
        private Area2D _levelClearedArea;

        private Dictionary<Config.UpgradeKey, bool> _upgradesOnLevelStart = null;

        /// <summary>
        /// Reference to the current level object.
        /// </summary>
        public static Level Current { get; private set; } = null;

        /// <summary>
        /// Set to true when loading level as empty for displaying animations etc.
        /// </summary>
        [Export] public bool LoadLevelAsEmpty = false;

        public override void _Ready()
        {
            InternalName = GetSceneFilePath()
                .Replace(Config.FilePathsAndDirectories.LevelDirectory, "")
                .Replace(".tscn", "");

            if (!LoadLevelAsEmpty)
            {
                GameManager.Instance.UiManager.TransitionTo(UiType.Hud);
                InitializeLevel();
            }
            
            GameManager.Instance.SessionData.CurrentLevel = this;
            AudioManager.Instance.PlayThemeMusic(StageThemeMusic);
        }

        private void InitializeLevel()
        {
            Camera = GetNode<CameraControl>("Camera");
            _playerSpawnPoint = GetNode<Node2D>("PlayerSpawnPoint").Position;
            _playerStartingPoint = _playerSpawnPoint;
            _levelClearedArea = GetNode<Area2D>("LevelClearedArea");
            _playerScene = GD.Load<PackedScene>(Config.FilePathsAndDirectories.PlayerScenePath);

            if (_playerScene == null)
            {
                GD.PrintErr("Failed to load player scene");
            }

            _player = GameManager.Instance.Player;
            _upgradesOnLevelStart = new Dictionary<Config.UpgradeKey, bool>(
                GameManager.Instance.SessionData.CurrentUpgrades
            );
            ConnectSignals();
            ResetPlayerToCheckPoint();
            SignalBus.Instance.EmitSignal(
                SignalBus.SignalName.PlayerSpawnPointChanged,
                _playerSpawnPoint
            );

            GameManager.Instance.CurrentLevel = this;
        }

        /// <summary>
        /// Sets reference to the current level.
        /// </summary>
        public override void _EnterTree()
        {
            Current = this;
        }

        public override void _ExitTree()
        {
            try
            {
                DisconnectSignals();
            }
            catch (Exception e)
            {
                GD.Print("Could not disconnect all signals. Ignore.");
            }
        }

        /// <summary>
        /// Call at gameover (player lost all lives) and wants to continue from level start.
        /// </summary>
        public void ResetLevel()
        {
            if (_player != null)
            {
                GD.Print("destroying player");
                _player.Destroy();
            }

            _playerSpawnPoint = _playerStartingPoint;
            SignalBus.Instance.EmitSignal(
                SignalBus.SignalName.PlayerSpawnPointChanged,
                _playerSpawnPoint
            );
            _player = _playerScene.Instantiate<Player>();
            _player.Position = _playerStartingPoint;
            AddChild(_player);
            InitializePlayerUpgrades(_upgradesOnLevelStart);
            GameManager.Instance.Player = _player;
            Camera.UpdatePlayerReference();
            Camera.CamState = CameraControl.CameraState.FollowingPlayer;
            Camera.MoveCameraToPosition(_player.GlobalPosition + 300 * Vector2.Right);
            AudioManager.Instance.PlayThemeMusic(StageThemeMusic);
        }

        /// <summary>
        /// Call when player dies but game still continues from last checkpoint.
        /// </summary>
        public void ResetPlayerToCheckPoint()
        {
            if (IsInstanceValid(_player))
            {
                _player.Destroy();
            }

            _player = _playerScene.Instantiate<Player>();
            _player.Position = _playerSpawnPoint;
            AddChild(_player);
            InitializePlayerUpgrades(GameManager.Instance.SessionData.CurrentUpgrades);
            GameManager.Instance.Player = _player;
            Camera.UpdatePlayerReference();
            Camera.CamState = CameraControl.CameraState.FollowingPlayer;
            Camera.MoveCameraToPosition(_player.GlobalPosition + 300 * Vector2.Right);
        }

        private void InitializePlayerUpgrades(Dictionary<Config.UpgradeKey, bool> upgradesDict)
        {
            foreach (var upgrade in upgradesDict)
            {
                int key = (int)upgrade.Key;
                SignalBus.Instance.EmitSignal(
                    SignalBus.SignalName.UpgradeStatusChanged,
                    key,
                    upgrade.Value
                );
            }
        }

        private void ConnectSignals()
        {
            SignalBus.Instance.UpgradeStatusChanged += OnUpgradeStatusChanged;
            SignalBus.Instance.PlayerSpawnPointChanged += OnPlayerSpawnPointChanged;
            if (Config.DebugMode.SignalConnections)
                GD.Print(
                    $"'{GetPath()}' started listening to SignalBus signal 'PlayerSpawnPointChanged'."
                );
            _levelClearedArea.BodyEntered += OnLevelClearedBodyEntered;
        }

        private void DisconnectSignals()
        {
            SignalBus.Instance.UpgradeStatusChanged -= OnUpgradeStatusChanged;
            SignalBus.Instance.PlayerSpawnPointChanged -= OnPlayerSpawnPointChanged;
            _levelClearedArea.BodyEntered -= OnLevelClearedBodyEntered;
        }

        private void OnUpgradeStatusChanged(int upgradeKey, bool enabled)
        {
            Config.UpgradeKey key = (Config.UpgradeKey)upgradeKey;
            _player.SetUpgrade(key, enabled);
            if (enabled)
            {
                GameManager.Instance.EnableUpgrade(key);
            }
            else
            {
                GameManager.Instance.DisableUpgrade(key);
            }
        }

        private void OnLevelClearedBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Player"))
            {
                GD.Print("Level Cleared! " + Name);
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.LevelCleared, Name);
            }
        }

        private void OnPlayerSpawnPointChanged(Vector2 playerSpawnPoint)
        {
            _playerSpawnPoint = playerSpawnPoint;
        }
        
    }
}