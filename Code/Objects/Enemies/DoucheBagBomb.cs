// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Script for a droppable bomb object.
    /// </summary>
    public partial class DoucheBagBomb : CharacterBody2D
    {
        public bool IsActive;
        private AnimationPlayer _animationPlayer;
        private Area2D _hitBox;
        private AnimatedSprite2D _animatedSprite;

        [Export]
        public float DropSpeedModifier = 0.5f;

        public override void _Ready()
        {
            _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
            _animationPlayer.AnimationFinished += OnAnimationFinished;
            _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
            _hitBox = GetNode<Area2D>("Hitbox");
            _hitBox.AreaEntered += OnHitboxAreaEntered;
        }

        private void OnHitboxAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Damager"))
            {
                Explode();
            }
        }

        private void OnAnimationFinished(StringName animName)
        {
            QueueFree();
        }

        public override void _PhysicsProcess(double delta)
        {
            if (IsActive)
            {
                Vector2 gravity = GetGravity() * (float)delta * DropSpeedModifier;
                KinematicCollision2D collision = MoveAndCollide(gravity);
                if (collision != null)
                {
                    CheckCollision(collision);
                }
            }
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Drop()
        {
            CallDeferred(nameof(DropThis));
            IsActive = true;
        }

        private void CheckCollision(KinematicCollision2D collision)
        {
            var body = collision.GetCollider();
            if (body is CharacterBody2D charBody)
            {
                if (charBody.IsInGroup("Player"))
                {
                    Explode();
                }
            }
            if (body is StaticBody2D staticBody)
            {
                if (staticBody.IsInGroup("Ground"))
                {
                    Explode();
                }
            }
        }

        public void Explode()
        {
            AudioManager.Instance.PlayExplosionSound();
            _animationPlayer.Play("explode");
        }

        private void DropThis()
        {
            _animatedSprite.Play("dropping");
            Reparent(GameManager.Instance.CurrentLevel);
        }
    }
}
