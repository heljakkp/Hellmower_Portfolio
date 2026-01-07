// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;
using Hellmower.States.Ui;

namespace Hellmower
{
    /// <summary>
    /// Manages the intro scene transitions.
    /// </summary>
    public partial class IntroManager : Node2D
    {
        [Export] private AnimationPlayer _animationPlayer;

        public override void _Ready()
        {
            _animationPlayer.AnimationFinished += OnAnimationFinished;
            GameManager.Instance.UiManager.Visible = false;
        }

        public override void _ExitTree()
        {
            _animationPlayer.AnimationFinished -= OnAnimationFinished;
        }

        private void OnAnimationFinished(StringName animName)
        {
            if (animName == "IntroAnimation")
            {
                GameManager.Instance.UiManager.Visible = true;
                GameManager.Instance.UiManager.TransitionTo(UiType.Hud);
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.LevelCleared, "IntroScene");
            }

        }
    }
}
