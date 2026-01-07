using Godot;
using System;

namespace Hellmower
{
    public partial class SignalBus : Node
    {
        /// <summary>
        /// Reference to the singleton instance of the <see cref="SignalBus"/> class.
        /// </summary>
        public static SignalBus Instance { get; private set; } = null;

        /// <summary>
        /// <para>Should be emitted when a new level starts.</para>
        ///
        /// <para>Pass the <see cref="Level"/> object as parameter.</para>
        /// </summary>
        [Signal]
        public delegate void LevelChangedEventHandler(Level level); // TODO: Change type to Level once ready!

        /// <summary>
        /// <para>Should be emitted when the player loses or gains a life.</para>
        /// <param name="newLives">The new value for lives.</param>
        /// </summary>
        [Signal]
        public delegate void LifeCountChangedEventHandler(int newLives);

        /// <summary>
        /// <para>Should be emitted when an upgrade is enabled or disabled.</para>
        ///
        /// <para>Pass the upgrade key (see <see cref="Config.UpgradeKey"/>) and enabled status as a
        /// parameters.</para>
        /// </summary>
        ///
        /// <example>
        /// <para><b>Enabling an upgrade:</b></para>
        /// <code>
        /// // Enables the jump upgrade.
        /// SignalBus.Instance.EmitSignal(
        ///     SignalBus.SignalName.UpgradeStatusChanged,
        ///     (int)Config.UpgradeKey.Jump,
        ///     true
        /// );
        /// </code>
        ///
        /// <para><b>Disabling an upgrade:</b></para>
        /// <code>
        /// // Disables the jump upgrade.
        /// SignalBus.Instance.EmitSignal(
        ///     SignalBus.SignalName.UpgradeStatusChanged,
        ///     (int)Config.UpgradeKey.Jump,
        ///     false
        /// );
        /// </code>
        /// </example>
        [Signal]
        public delegate void UpgradeStatusChangedEventHandler(int upgradeKey, bool enabled);

        /// <summary>
        /// Emitted when player shoots or reloads the front shooting shotgun weapon. Used to update UI. Usage:
        /// When player shoots, emit signal with int 1 or 2 to indicate which chamber was emptied. Use -1 for reloadtime
        /// if the chamber is not being reloaded (example chamber one is emptied so reload does not start yet). When
        /// chamber two is emptied, emit similar signal to update UI, then emit again for chamber 1 with reload time to
        /// indicate it's being now reloaded.
        /// </summary>
        /// <param name="chamberToUpdate">Should be 1 or 2 depending on which chamber was emptied/reloaded.</param>
        /// <param name="reloadTime">-1 indicates the chamber was emptied, but is not being reloaded. Positive value
        /// indicates that chamber was emptied and reload starts for that chamber and the time it takes to reload.</param>
        [Signal]
        public delegate void ShotgunStateUpdatedEventHandler(int chamberToUpdate, float reloadTime = -1.0f);

        /// <summary>
        /// Should be emitted when an entity (player or
        /// </summary>
        /// <param name="node">The node that died.</param>
        [Signal]
        public delegate void EntityDeathEventHandler(Node node);

        /// <summary>
        /// Should be emitted when the score changes.
        /// </summary>
        /// <param name="newScore">The new value for score.</param>
        [Signal]
        public delegate void ScoreChangedEventHandler(int newScore);

        /// <summary>
        /// Should be emitted when player spawn point changes (for example progressing in a level).
        /// </summary>
        /// <param name="playerSpawnPoint">Vector 2 containing the new spawn point.</param>
        [Signal]
        public delegate void PlayerSpawnPointChangedEventHandler(Vector2 playerSpawnPoint);

        /// <summary>
        /// Should be emitted when a level is cleared.
        /// </summary>
        /// <param name="clearedLevelName">String of the cleared level's name.</param>
        [Signal]
        public delegate void LevelClearedEventHandler(string clearedLevelName);
        
        /// <summary>
        /// Emitted when player dies and has lost their last life.
        /// </summary>
        [Signal]
        public delegate void GameOverEventHandler();

        /// <summary>
        /// Tells the <see cref="GameManager"/> to start a new game.
        /// </summary>
        [Signal]
        public delegate void RequestGameStartNewEventHandler();

        /// <summary>
        /// Tells the <see cref="GameManager"/> to quit the game.
        /// </summary>
        [Signal]
        public delegate void RequestGameQuitEventHandler();

        /// <summary>
        /// Sets the <see cref="Instance"/> reference and connects signals to
        /// internal methods for debuggin purposes.
        /// </summary>
        public override void _Ready()
        {
            foreach (var child in GetTree().Root.GetChildren())
            {
                if (child is SignalBus sb)
                {
                    Instance = sb;
                    LevelChanged += OnLevelChanged;
                    LifeCountChanged += OnLifeCountChanged;
                    UpgradeStatusChanged += OnUpgradeStatusChanged;
                    EntityDeath += OnEntityDeath;
                    ScoreChanged += OnScoreChanged;
                    PlayerSpawnPointChanged += OnPlayerSpawnPointChanged;
                    LevelCleared += OnLevelCleared;
                    ShotgunStateUpdated += OnShotgunStateUpdated;
                    GameOver += OnGameOver;
                    GD.Print($"SignalBus: Initialization completed");
                    break;
                }
            }

            if (Instance == null)
            {
                GD.PushError("SignalBus: Failed to initialize instance.");
            }
        }

        /// <summary>
        /// Disconnects signals when the node exits the tree.
        /// </summary>
        public override void _ExitTree()
        {
            GD.Print("SignalBus: Disconnecting signals.");
            LevelChanged -= OnLevelChanged;
            LifeCountChanged -= OnLifeCountChanged;
            UpgradeStatusChanged -= OnUpgradeStatusChanged;
            EntityDeath -= OnEntityDeath;
            ScoreChanged -= OnScoreChanged;
            LevelCleared -= OnLevelCleared;
            PlayerSpawnPointChanged -= OnPlayerSpawnPointChanged;
            ShotgunStateUpdated -= OnShotgunStateUpdated;
            GameOver -= OnGameOver;
            GD.Print("SignalBus: Exiting tree.");
        }

        // These methods are only for debugging purposes.

        private void PrintMessage(StringName signalName, string args)
        {
            GD.Print($"SignalBus emitted: {signalName}({args})");
        }

        private void OnLevelChanged(Level newLevel) =>
            PrintMessage(SignalName.LevelChanged, newLevel.DisplayName);

        private void OnLifeCountChanged(int amountChanged) =>
            PrintMessage(SignalName.LifeCountChanged, $"{amountChanged}");

        private void OnUpgradeStatusChanged(int upgradeKey, bool enabled) =>
            PrintMessage(SignalName.UpgradeStatusChanged, $"{(Config.UpgradeKey)upgradeKey}, {enabled}");

        private void OnEntityDeath(Node node) =>
            PrintMessage(SignalName.EntityDeath, $"{node.Name}:{node.GetType()}");

        private void OnScoreChanged(int amountChanged) =>
            PrintMessage(SignalName.ScoreChanged, $"{amountChanged}");

        private void OnPlayerSpawnPointChanged(Vector2 playerSpawnPoint) =>
            PrintMessage(SignalName.PlayerSpawnPointChanged, $"{playerSpawnPoint}");
        private void OnLevelCleared(string clearedLevelName) =>
            PrintMessage(SignalName.LevelCleared, $"{clearedLevelName}");

        private void OnShotgunStateUpdated(int chamberToUpdate, float reloadTime) =>
            PrintMessage(SignalName.ShotgunStateUpdated, $"{chamberToUpdate},  {reloadTime}");
        
        private void OnGameOver() =>
            PrintMessage(SignalName.GameOver, $"Game Over signal called!");
    }
}
