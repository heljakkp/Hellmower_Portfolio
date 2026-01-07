// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Handles the logic for a player attack which shoots a stream of vomit upwards.
    /// </summary>
    public partial class UpShooter : Node2D
    {
        [Export]
        public Timer UpShooterTimer;

        [Export]
        private Player _player;

        [Export]
        private AnimatedSprite2D _upShooterSprite;

        [Export]
        private DamageComponent _damageComponent;

        private bool _canShoot = true;
        private AnimatedSprite2D _previousPlayerBody;
        private AnimationPlayer _upshooterAnimationPlayer;

        public bool UpShooterEnabled;
        
        // HACK: Use this simple flag and animation scheme for now as there's only two versions of the attack.
        // TODO: Change the mechanics if implementation changes.
        public bool IsMutated;
        private string _defaultShootAnimation = "shoot";
        private string _mutatedShootAnimation = "shoot_2";
        
        public override void _Ready()
        {
            _upshooterAnimationPlayer =  GetNode<AnimationPlayer>("UpShooterAnimationPlayer");
            _upshooterAnimationPlayer.AnimationFinished += OnAnimationFinished;
        }

        public override void _Process(double delta)
        {
            if (Input.IsActionPressed("shootup") && _player.IsActive && UpShooterEnabled && _canShoot)
            {
                Shoot();
            }
        }

        private void Shoot()
        {
            AudioManager.Instance.PlayUpShootSound();
            _canShoot = false;
            _player.ActiveBodySprite.Visible = false;
            if (!IsMutated)
            {
                _upshooterAnimationPlayer.Play(_defaultShootAnimation);
            }
            else
            {
                _upshooterAnimationPlayer.Play(_mutatedShootAnimation);
            }
        }

        #region Signals
        private void onUpShooterTimerTimeout()
        {
            _canShoot = true;
        }

        private void OnAnimationFinished(StringName animName)
        {
            _player.ActiveBodySprite.Visible = true;
            _canShoot = true;
        }

        #endregion
    }
}
