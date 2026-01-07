using Godot;
using System;
using System.Collections.Generic;

namespace Hellmower
{
    public partial class SessionData
    {
        private Level _currentLevel;
        private int _currentLives;
        private int _currentScore;
        private Dictionary<Config.UpgradeKey, bool> _currentUpgrades; // TODO: Change upgrade dict type to godot dict.
        private bool _currentLevelCleared;

        /// <summary>
        /// The level the player is currently playing.
        /// </summary>
        public Level CurrentLevel
        {
            get => _currentLevel;
            set
            {
                _currentLevel = value;
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.LevelChanged, _currentLevel);
            }
        }

        /// <summary>
        /// Current health of the player.
        /// </summary>
        public int CurrentLives
        {
            get => _currentLives;
            set
            {
                var newLives = Math.Clamp(value, Config.LevelSettings.MinimumLives, Config.LevelSettings.MaximumLives);
                _currentLives = newLives;
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.LifeCountChanged, _currentLives);
            }
        }

        /// <summary>
        /// Current score (aka how many enemies the player has killed).
        ///
        /// <remarks>
        /// This value is reset when the player dies or reaches the max kill count.
        /// Reaching max kill count should grant the player an extra life.
        /// </remarks>
        /// </summary>
        public int CurrentScore
        {
            get => _currentScore;
            set
            {
                _currentScore = Math.Clamp(value, 0, int.MaxValue);
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.ScoreChanged, _currentScore);
            }
        }

        /// <summary>
        /// Dictionary containing the currently available upgrades. Keys are defined in <see cref="Config.UpgradeKey"/>.
        /// If the value is <c>true</c>, the upgrade is available for the player.
        /// </summary>
        public Dictionary<Config.UpgradeKey, bool> CurrentUpgrades
        {
            get => _currentUpgrades;
            set
            {
                var isValidValue = true;

                if (!value.ContainsKey(Config.UpgradeKey.ShootFront))
                {
                    GD.PushError($"Missing key: {Config.UpgradeKey.ShootFront}");
                    isValidValue = false;
                }

                if (!value.ContainsKey(Config.UpgradeKey.Melee))
                {
                    GD.PushError($"Missing key: {Config.UpgradeKey.Melee}");
                    isValidValue = false;
                }

                if (!value.ContainsKey(Config.UpgradeKey.Jump))
                {
                    GD.PushError($"Missing key: {Config.UpgradeKey.Jump}");
                    isValidValue = false;
                }

                if (!value.ContainsKey(Config.UpgradeKey.ShootUp))
                {
                    GD.PushError($"Missing key: {Config.UpgradeKey.ShootFront}");
                    isValidValue = false;
                }

                if (!isValidValue)
                {
                    GD.PushError($"Invalid upgrades dictionary, using initial values.");
                    _currentUpgrades = Config.LevelSettings.InitialUpgrades;
                }
                else
                {
                    _currentUpgrades = value;
                }
            }
        }

        /// <summary>
        /// If the current level has already been cleared. Used when loading
        /// saved data.
        /// </summary>
        public bool CurrentLevelCleared { get; set; }

        /// <summary>
        /// Creates a <see cref="SessionData"/> object with the initial values
        /// stored in <see cref="Config"/>.
        /// </summary>
        public SessionData()
        {
            _currentLevel = null;
            _currentLives = Config.LevelSettings.InitialLives;
            _currentScore = 0;
            _currentUpgrades = new Dictionary<Config.UpgradeKey, bool>(Config.LevelSettings.InitialUpgrades);
            //_currentUpgrades = Config.LevelSettings.InitialUpgrades;
        }
    }
}
