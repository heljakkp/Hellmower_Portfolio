using Godot;
using System;

namespace Hellmower.Ui
{
    public partial class Hud : Control
    {
        [Export]
        private HudElementValueDisplayIcon _livesDisplay;

        [Export]
        private HudElementValueDisplay _scoreDisplay;

        [Export]
        private HudElementValueDisplay _levelDisplay;

        private int _maxScore;

        public override void _Ready()
        {
            _maxScore = Config.LevelSettings.MaximumScore;
            UpdateLivesDisplay(GameManager.Instance.SessionData.CurrentLives);
            UpdateScoreDisplay(GameManager.Instance.SessionData.CurrentScore);
            UpdateLevelDisplay(GameManager.Instance.SessionData.CurrentLevel.DisplayName);
        }

        public override void _EnterTree()
        {
            SignalBus.Instance.ScoreChanged += OnScoreChanged;
            SignalBus.Instance.LifeCountChanged += OnLifeCountChanged;
            SignalBus.Instance.LevelChanged += OnLevelChanged;
            SignalBus.Instance.ShotgunStateUpdated += OnShotgunStateUpdated;
        }

        public override void _ExitTree()
        {
            SignalBus.Instance.ScoreChanged -= OnScoreChanged;
            SignalBus.Instance.LifeCountChanged -= OnLifeCountChanged;
            SignalBus.Instance.LevelChanged -= OnLevelChanged;
            SignalBus.Instance.ShotgunStateUpdated -= OnShotgunStateUpdated;
        }

        #region Signal listeners

        private void OnScoreChanged(int score)
        {
            UpdateScoreDisplay(score);
        }

        private void OnLifeCountChanged(int lives)
        {
            UpdateLivesDisplay(lives);
        }

        private void OnLevelChanged(Level level)
        {
            UpdateLevelDisplay(level.DisplayName);
        }

        private void OnShotgunStateUpdated(int chamber, float reloadTime)
        {
            GD.Print($"Shotgun UI updated! Chamber {chamber} called with reload time {reloadTime}");
        }

        #endregion

        /// <summary>
        /// Updates the score displayed in the HUD.
        /// </summary>
        /// <param name="newScore">How much did the score change (not used).</param>
        private void UpdateScoreDisplay(int newScore)
        {
            _scoreDisplay.Value = $"{newScore} / {_maxScore}";
        }

        /// <summary>
        /// Updates the number of lives displayed in the HUD.
        /// </summary>
        /// <param name="newLives">How much did the lives change (not used).</param>
        private void UpdateLivesDisplay(int newLives)
        {
            try
            {
                int oldLives = int.Parse(_livesDisplay.Value);

                if (newLives > oldLives)
                {
                    _livesDisplay.PlayIconAnimation("value_increased");
                }
                else if (newLives < oldLives)
                {
                    _livesDisplay.PlayIconAnimation("value_decreased");
                }
            }
            catch (Exception e)
            {
                // do nothing
            }

            _livesDisplay.Value = $"{newLives}";
        }

        /// <summary>
        /// Updates the level name displayed in the HUD.
        /// </summary>
        /// <param name="levelName">The name of the currently open level.</param>
        private void UpdateLevelDisplay(string levelName)
        {
            _levelDisplay.Value = levelName;
        }
    }
}
