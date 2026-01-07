// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Enemy specific movement for enemy of type TaxBear.
    /// </summary>
    public partial class TaxBearMovement : EnemyMovement
    {
        private Enemy _parentNode;

        [Export] private float _speed = 30;
        [Export] private EnemyForwardShooter _enemyForwardShooter;

        public override void _Ready()
        {
            base._Ready();
            _parentNode = this.GetParent<Enemy>();
        }

        public override bool IsAffectedByGravity { get; set; } = true;
        

        // Enemy specific movement for TaxBear.
        public override void MoveEnemy(double delta)
        {
            if (_parentNode.IsActive)
            {
                CharacterBody.Velocity = new Vector2(0, CharacterBody.Velocity.Y);
                Vector2 direction = Vector2.Right;
                Vector2 movement = direction * _speed;
                CharacterBody.Velocity += movement;
                CharacterBody.MoveAndSlide();
            }
        }
    }
}