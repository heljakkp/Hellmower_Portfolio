// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System;
using Godot;

namespace Hellmower
{
    /// <summary>
    /// A generic script for any kind of forward moving bullet.
    /// </summary>
    public partial class EnemyGenericBullet : Node2D
    {
        [Export]
        public float BulletSpeed { get; set; } = 200.0f;

        [Export]
        public Vector2 MovementDirection { get; set; } = Vector2.Left;

        private Area2D _hitbox;
        private VisibleOnScreenNotifier2D _visibleOnScreenNotifier;
        private Area2D _damageArea;

        public override void _Ready()
        {
            base._Ready();
            _hitbox = GetNode<Area2D>("Hitbox");
            _hitbox.AreaEntered += OnHitboxAreaEntered;
            _visibleOnScreenNotifier = GetNode<VisibleOnScreenNotifier2D>(
                "VisibleOnScreenNotifier2D"
            );
            _visibleOnScreenNotifier.ScreenExited += OnScreenExited;
            SignalBus.Instance.EntityDeath += OnEntityDeath;
            if (Config.DebugMode.SignalConnections)
                GD.Print($"'{GetPath()}' started listening to SignalBus signal 'OnEntityDeath'.");

            _damageArea = GetNode<Area2D>("DamageComponent/DamageArea");
            _damageArea.AreaEntered += OnDamageAreaEntered;
        }

        public override void _ExitTree()
        {
            _hitbox.AreaEntered -= OnHitboxAreaEntered;
            _visibleOnScreenNotifier.ScreenExited -= OnScreenExited;
            SignalBus.Instance.EntityDeath -= OnEntityDeath;
            _damageArea.AreaEntered -= OnDamageAreaEntered;
        }

        private void OnEntityDeath(Node node)
        {
            if (node.Name == "Player")
            {
                Die();
            }
        }

        private void OnDamageAreaEntered(Area2D area)
        {
            Die();
        }

        public override void _PhysicsProcess(double delta)
        {
            base._PhysicsProcess(delta);
            StraightMovement(delta);
        }

        private void OnScreenExited()
        {
            Die();
        }

        private void StraightMovement(double delta)
        {
            Vector2 velocity = MovementDirection * BulletSpeed * (float)delta;
            Position += velocity;
        }

        private void Die()
        {
            AudioManager.Instance.PlayHitSound();
            try
            {
                QueueFree();
            }
            catch (Exception e)
            {
                GD.Print("Bullet death called multiple times. This can happen due to certain signals triggering " +
                         "from more than one source. Ignore.");
            }
        }

        private void OnHitboxAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Damager"))
            {
                Die();
            }
        }
    }
}
