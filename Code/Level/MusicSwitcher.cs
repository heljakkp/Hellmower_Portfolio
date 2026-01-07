// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Changes the music currently playing when the player crosses the collision area. Resets on game over.
    /// Checks for both BodyEntered and AreaEntered to be in group "Player".
    /// </summary>
    public partial class MusicSwitcher : Node2D
    {
        private Area2D _triggerArea;
        private bool _isAreaTriggered;

        [Export]
        public Config.StageThemeMusic MusicTheme;

        [Export]
        private Config.StageThemeMusic _fromMusic;

        [Export]
        private Config.StageThemeMusic _toMusic;

        public override void _Ready()
        {
            _triggerArea = GetNode<Area2D>("TriggerArea");
            _triggerArea.AreaEntered += OnAreaEntered;
            _triggerArea.BodyEntered += OnBodyEntered;
            SignalBus.Instance.GameOver += OnGameOver;
        }

        public override void _ExitTree()
        {
            _triggerArea.AreaEntered -= OnAreaEntered;
            _triggerArea.BodyEntered -= OnBodyEntered;
            SignalBus.Instance.GameOver -= OnGameOver;
        }

        private void OnGameOver()
        {
            _isAreaTriggered = false;
        }

        private void OnBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Player") && !_isAreaTriggered)
            {
                GD.Print("Switching music to " + MusicTheme);
                _isAreaTriggered = true;
                AudioManager.Instance.PlayThemeMusic(MusicTheme, true);
            }
        }

        private void OnAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Player") && !_isAreaTriggered)
            {
                GD.Print("Switching music to " + MusicTheme);
                _isAreaTriggered = true;
                AudioManager.Instance.PlayThemeMusic(MusicTheme, true);
            }
        }
    }
}
