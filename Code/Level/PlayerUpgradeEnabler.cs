// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Enables an upgrade for the player when they cross this Area2D. 
    /// </summary>
    public partial class PlayerUpgradeEnabler : Area2D
    {
        [Export]
        private Config.UpgradeKey _key;

        [Export]
        private bool _enabled = true;

        [Export]
        private Label _upgradeLabel;

        [Export]
        private float _textPopupTime = 0.2f;

        [Export]
        private float _textDisplayTime = 5f;

        [Export]
        private float _spriteDisapperTime = 0.5f;

        private bool _isCollected;
        private Sprite2D _sprite;

        public override void _Ready()
        {
            base._Ready();
            BodyEntered += OnBodyEntered;
            _upgradeLabel.Scale = Vector2.Zero;
            SignalBus.Instance.GameOver += OnGameOver;
            _sprite = GetNode<Sprite2D>("Sprite2D");
        }

        public override void _ExitTree()
        {
            BodyEntered -= OnBodyEntered;
            SignalBus.Instance.GameOver -= OnGameOver;
        }

        private void OnBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Player") && !_isCollected)
            {
                AudioManager.Instance.PlayUpgradeSound();
                GD.Print($"Changing player upgrade {_key} to {_enabled}.");
                SignalBus.Instance.EmitSignal(
                    SignalBus.SignalName.UpgradeStatusChanged,
                    (int)_key,
                    _enabled
                );
                _isCollected = true;
                Tween collectTween = GetTree().CreateTween();
                Tween textTween = GetTree().CreateTween();
                collectTween.TweenProperty(_sprite, "scale", Vector2.Zero, _spriteDisapperTime);
                textTween.TweenProperty(_upgradeLabel, "scale", Vector2.One, _textPopupTime);
                textTween.TweenProperty(_upgradeLabel, "scale", Vector2.One, _textDisplayTime);
                textTween.TweenProperty(_upgradeLabel, "scale", Vector2.Zero, _textPopupTime);
            }
        }

        private void OnGameOver()
        {
            _sprite.Scale = new Vector2(1, 1);
            _isCollected = false;
            _upgradeLabel.Scale = Vector2.Zero;
        }
    }
}
