// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System.Collections.Generic;
using Hellmower.PhysicsTools;
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Base class for controlling enemy behaviour. Inherit all individual enemies from this class. Do not include
    /// any movement scripts here, use EnemyMovement instead in a separate node to control enemy movements.
    /// </summary>
    public abstract partial class Enemy : CharacterBody2D
    {
        [Export] public AnimatedSprite2D EnemySprite;
        
        [Export] public AnimatedSprite2D DeathSprite; 

        public bool IsActive { get; set; } = false;
        
        private Area2D _hitbox;
        private Area2D _activationTrigger;
        private DamageComponent _damageComponent;
        

        private bool _isDeathAnimationPlaying;

        public override void _Ready()
        {
            _hitbox = GetNode<Area2D>("Hitbox");
            _hitbox.AreaEntered += OnHitboxAreaEntered;
            _damageComponent = GetNode<DamageComponent>("DamageComponent");
            _damageComponent.DamageArea.AreaEntered += OnDamageAreaBodyEntered;
            _activationTrigger = GetNode<Area2D>("ActivationTrigger");
            _activationTrigger.BodyEntered += OnActivationTriggerBodyEntered;
            DeathSprite.AnimationFinished += OnDeathAnimationFinished;
        }

        private void OnDamageAreaBodyEntered(Area2D area)
        {
            if (area.IsInGroup("Player"))
            {
                PlayerEnteredDamageComponent();
            }
        }

        public override void _ExitTree()
        {
            _hitbox.AreaEntered -= OnHitboxAreaEntered;
            _activationTrigger.BodyEntered -= OnActivationTriggerBodyEntered;
            DeathSprite.AnimationFinished -= OnDeathAnimationFinished;
        }

        public virtual void PlayerEnteredDamageComponent()
        {
        }
        
        

        /// <summary>
        /// Called when death animation sprite finishes playing. This method will destroy the enemy object.
        /// </summary>
        private void OnDeathAnimationFinished()
        {
            QueueFree();
        }

        #region Signals

        private void OnActivationTriggerBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Player"))
            {
                IsActive = true;
                _EnemyActivated();
            }
        }

        private void OnHitboxAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Damager")  && !_isDeathAnimationPlaying)
            {
                if (area.GetParent() is DamageComponent component)
                {
                    component.RunParticles();
                }
                _isDeathAnimationPlaying = true;
                _Die();
            }
        }

        #endregion
        
        
        /// <summary>
        /// Override for any behaviours to be implemented once the enemy activates (Player crosses the activation
        /// collider)
        /// </summary>
        public virtual void _EnemyActivated()
        {
            
        }
    
        
        /// <summary>
        /// Die method does not call the enemy object to be destroyed. It will disable all colliders, hide the enemy
        /// sprite and call for AnimatedSprite2D for the death animation to play. Object destruction is implemented
        /// in method which is called when the death animation finishes. 
        /// </summary>
        public virtual void _Die()
        {
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.EntityDeath, this);
            GD.Print(this.Name + " died");
            IsActive = false;
            List<Node> colliders = PhysicsUtils.Get2DColliders(this);
            PhysicsUtils.Disable2DColliders(colliders);
            PhysicsUtils.Disable2DPhysics(this);
            EnemySprite.Visible = false;
            DeathSprite.Visible = true;
            DeathSprite.Play();
        }
    }
}
