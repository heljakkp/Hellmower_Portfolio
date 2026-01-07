// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).
using System;
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Specific behaviour for the enemy of type DoucheBag. This covers both the bomber and diver variant of the same
    /// enemy. Adding a bomb to the enemy will change it to the bomber variant. For the diver to work the TargetsPlayer
    /// flag needs to be enabled. 
    /// </summary>
    public partial class EnemyDroppingDouchebag : Enemy
    {
        // Decides if the enemy type is a bomber or diver. This will also change the sprite to match the enemy type.
        [Export]
        public bool HasBomb;

        [Export]
        public PackedScene BombScene;
        
        // If enabled, the enemy will dive towards the player once they're close enough (set in the diving distance).
        [Export]
        public bool TargetsPlayer;
        
        // Distance in pixels to activate the enemy diving mode where it will beeline towards the player.
        [Export]
        public float DivingDistance = 150;

        private Area2D _bombTriggerArea;
        private Vector2 _bombSpawnPoint;
        private DoucheBagBomb _currentBomb;
        private VisibleOnScreenNotifier2D _visibilityNotifier;

        public override void _Ready()
        {
            base._Ready();
            if (HasBomb)
            {
                EnemySprite.Play("bomber");
                DeathSprite.Animation = "bomber";
                _bombTriggerArea = GetNode<Area2D>("BombDropTriggerArea");
                _bombTriggerArea.BodyEntered += OnBombDropTriggerBodyEntered;
                _bombSpawnPoint = GetNode<Node2D>("BombSpawnPoint").Position;
                if (BombScene == null)
                {
                    GD.PushError("DoucheBag bomb scene is not set in editor");
                }

                _currentBomb = BombScene.Instantiate<DoucheBagBomb>();
                AddChild(_currentBomb);
                _currentBomb.Position = _bombSpawnPoint;
            }
            _visibilityNotifier = GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
            _visibilityNotifier.ScreenExited += OnScreenExited;
        }

        public override void PlayerEnteredDamageComponent()
        {
            _Die();
        }

        private void OnScreenExited()
        {
            if (IsActive)
            {
                QueueFree();
            }
        }

        public override void _ExitTree()
        {
            try
            {
                _bombTriggerArea.BodyEntered -= OnBombDropTriggerBodyEntered;
                _visibilityNotifier.ScreenExited -= OnScreenExited;
            }
            catch (Exception e)
            {
                GD.Print(
                    "Douchebag attempting to disconnect signals which are already disconnected. Ignore."
                );
            }
        }

        private void OnBombDropTriggerBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Player"))
            {
                DropBomb();
            }
        }

        private void DropBomb()
        {
            AudioManager.Instance.PlayBombDropSound();
            _currentBomb.Drop();
        }

        public override void _Die()
        {
            AudioManager.Instance.PlayHitSound();
            AudioManager.Instance.PlayEnemyDeathSound2();
            if (IsInstanceValid(_currentBomb) && !_currentBomb.IsActive)
            {
                _currentBomb.Explode();
            }

            base._Die();
        }
    }
}
