// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Manages the ending scene transitions.
    /// </summary>
    public partial class EndingSceneManager : Node2D
    {
        [Export] private AnimationPlayer _animationPlayer;
        public override void _Ready()
        {
            base._Ready();
            GameManager.Instance.UiManager.Visible = false;
            _animationPlayer.AnimationFinished += OnAnimationFinished;
        }
        
        private void OnAnimationFinished(StringName animName)
        {
            if (animName == "Ending")
            {
                _animationPlayer.Play("Credits");
            }
            if (animName == "Credits")
            {
                GameManager.Instance.UiManager.Visible = true;
                GameManager.Instance.ReturnToMainMenu();
            }

        }
    }
}