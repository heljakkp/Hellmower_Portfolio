// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Base script for moving an enemy. This can be used for static enemies affected by gravity, but for custom
    /// movement it's expected to inherit from this class.
    /// </summary>
    public partial class EnemyMovement : Node2D
    {
        [Export] public CharacterBody2D CharacterBody;
        [Export] public virtual bool IsAffectedByGravity { get; set; } = true;

        public override void _Ready()
        {
            if (CharacterBody == null)
            {
                GD.PrintErr($"EnemyBody for {Name} is not assigned in EnemyMovement");
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (IsAffectedByGravity)
            {
                AddGravity(delta);
            }
            MoveEnemy(delta);
        }

        public virtual void MoveEnemy(double delta)
        {
        }

        private void AddGravity(double delta)
        {
            Vector2 gravityVelocity = Vector2.Zero;
            if (CharacterBody.IsOnFloor())
            {
                gravityVelocity.Y = 0;
            }
            else
            {
                gravityVelocity += CharacterBody.GetGravity() * (float)delta;
            }
            CharacterBody.Velocity += gravityVelocity;
        }
    }
}