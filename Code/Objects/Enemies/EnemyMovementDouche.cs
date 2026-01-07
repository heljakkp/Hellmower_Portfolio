// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Specific behaviour for the enemy of type DoucheBag.
    /// </summary>
    public partial class EnemyMovementDouche : EnemyMovement
    {
        private EnemyDroppingDouchebag _parentNode;

        public override bool IsAffectedByGravity { get; set; } = false;

        [Export]
        public float Speed = 200f;

        [Export]
        public float DivingSpeed = 400f;

        public override void _Ready()
        {
            _parentNode = (EnemyDroppingDouchebag)GetParent<Enemy>();

            if (_parentNode == null)
            {
                GD.PushError("Parent Node is null on Douchebag Enemy");
            }
        }

        public override void MoveEnemy(double delta)
        {
            if (_parentNode.IsActive)
            {
                Vector2 direction = Vector2.Left;
                if (_parentNode.TargetsPlayer && GetDistanceToPlayer() < _parentNode.DivingDistance)
                {
                    direction = TargetPlayer();
                    // If enemy passes beyond the player in X direction, it should not start to reverse towards the
                    // player but instead keep going forward.
                    if (direction.X > 0)
                    {
                        direction.X = -1;
                    }
                    Speed = DivingSpeed;
                }
                CharacterBody.Velocity = direction * Speed;
                CharacterBody.MoveAndSlide();
            }
        }

        private float GetDistanceToPlayer()
        {
            return (
                GameManager.Instance.Player.GlobalPosition - _parentNode.GlobalPosition
            ).Length();
        }

        private Vector2 TargetPlayer()
        {
            AudioManager.Instance.PlayDiveBombSound();
            Vector2 playerPos = GameManager.Instance.Player.GlobalPosition;
            Vector2 direction = playerPos - _parentNode.GlobalPosition;
            direction = direction.Normalized();
            return direction;
        }
    }
}
