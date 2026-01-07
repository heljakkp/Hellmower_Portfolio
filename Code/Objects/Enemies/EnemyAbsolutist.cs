// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Specific behaviour for the enemy of type Absolutist.
    /// He will simply wait for the player to come close and then charge and attack.
    /// </summary>
    public partial class EnemyAbsolutist : Enemy
    {
        [Export]
        private AnimationPlayer _attackAnimationPlayer;

        [Export]
        private Timer _attackTimer;

        [Export]
        private float _attackAnimationSpeed = 1.0f;

        [Export]
        private float _attackCooldown = 1.0f;

        [Export]
        private AnimatedSprite2D _attackSprite;

        private AudioStreamPlayer2D _enemyLaughPlayer;

        public override void _Ready()
        {
            base._Ready();
            if (_attackAnimationPlayer == null || _attackTimer == null || _attackSprite == null)
            {
                GD.PushError($"Exports not set correctly in editor for {Name}!");
            }

            _attackAnimationPlayer.SpeedScale = _attackAnimationSpeed;

            _attackTimer.Timeout += OnAttackTimerTimeout;
            _attackTimer.WaitTime = _attackCooldown;
            _attackTimer.Start();
            _enemyLaughPlayer = GetNode<AudioStreamPlayer2D>("EnemyLaughPlayer");
        }

        public override void _ExitTree()
        {
            _attackTimer.Timeout -= OnAttackTimerTimeout;
        }

        private void OnAttackTimerTimeout()
        {
            if (IsActive)
            {
                _attackAnimationPlayer.Play("attack");
                _attackTimer.Start();
            }
        }

        public override void _Die()
        {
            AudioManager.Instance.PlayHitSound();
            AudioManager.Instance.PlayEnemyDeathSound1();
            _attackAnimationPlayer.Play("death");
            _enemyLaughPlayer.Stop();
            base._Die();
        }

        public override void _EnemyActivated()
        {
            _enemyLaughPlayer.Play();
        }
    }
}
