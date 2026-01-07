// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Enemy specific movement script for an enemy type Absolutist.
    /// </summary>
    public partial class EnemyMovementAbsolutist : EnemyMovement
    {
        [Export] private float _speed = 150f;
        
        private Enemy _parentNode;

        public override void _Ready()
        {
            _parentNode = GetParent<Enemy>();
            
        }

        public override bool IsAffectedByGravity { get; set; } = true;
        
        public override void MoveEnemy(double delta)
        {
            
            if (_parentNode.IsActive)
            {
                CharacterBody.Velocity = new Vector2(0, CharacterBody.Velocity.Y);
                Vector2 direction = Vector2.Left;
                Vector2 movement = direction * _speed;
                CharacterBody.Velocity += movement;
                CharacterBody.MoveAndSlide();
            }
        }
    }
}