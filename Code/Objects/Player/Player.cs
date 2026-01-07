// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System;
using System.Collections.Generic;
using Godot;
using Hellmower.PhysicsTools;

namespace Hellmower
{
    /// <summary>
    /// The main scipt for managing the player. Contains logic for upgrading the player. Movement controls are separated
    /// into a PlayerController.cs script and not handled by this script.
    /// </summary>
    public partial class Player : CharacterBody2D
    {
        public PlayerController PlayerController { get; private set; }
        private Area2D _hitbox;

        private AnimationPlayer _playerAnimationPlayer;

        [Export]
        private AnimatedSprite2D _defaultBodySprite;

        [Export]
        private AnimatedSprite2D _shotgunBodySprite;

        [Export]
        private AnimatedSprite2D _wingsBodySprite;

        [Export]
        private AnimatedSprite2D _burbBodySprite;

        [Export]
        private AnimatedSprite2D _meleeBodySprite;

        public AnimatedSprite2D ActiveBodySprite { get; set; }

        public bool IsActive { get; set; }
        public VisibleOnScreenNotifier2D VisibleOnScreenNotifier { get; private set; }

        [Export]
        private FrontShooter _frontShooter;

        [Export]
        private UpShooter _upShooter;

        [Export]
        private ActivatedMelee _activatedMelee;

        public bool JumpUpgradeEnabled { get; private set; }
        public bool FrontShooterUpgradeEnabled { get; private set; }
        public bool UpShooterUpgradeEnabled { get; private set; }
        public bool MeleeUpgradeEnabled { get; private set; }

        #region  constants

        private const string AnimationNameShotgunIdleDefault = "default";
        private const string AnimationNameShotgunShootDefault = "shoot";

        private const string AnimationNameShotgunIdleMutationOne = "shotgun2_idle";
        private const string AnimationNameShotgunShootMutationOne = "shotgun2_shoot";

        private const string AnimationNameShotgunIdleMutationTwo = "shotgun3_idle";
        private const string AnimationNameShotgunShootMutationTwo = "shotgun3_shoot";

        #endregion


        public override void _Ready()
        {
            AudioManager.Instance.PlayEngineSound();
            IsActive = true;
            PlayerController = GetNode<PlayerController>("%PlayerController");
            _hitbox = GetNode<Area2D>("Hitbox");
            _playerAnimationPlayer = GetNode<AnimationPlayer>("PlayerAnimationPlayer");
            ActiveBodySprite = _defaultBodySprite;
            VisibleOnScreenNotifier = GetNode<VisibleOnScreenNotifier2D>(
                "VisibleOnScreenNotifier2D"
            );

            ConnectSignals();
        }

        public override void _ExitTree()
        {
            base._ExitTree();
            if (IsActive)
            {
                AudioManager.Instance.KillEngineSound();
            }
            
            DisconnectSignals();
        }

        public void SetUpgrade(Config.UpgradeKey upgradeKey, bool isEnabled)
        {
            switch (upgradeKey)
            {
                case Config.UpgradeKey.None:
                    //GD.Print("Upgrade called on None key.");
                    break;
                case Config.UpgradeKey.Jump:
                    JumpUpgradeEnabled = isEnabled;
                    PlayerController.JumpUpgradeEnabled = isEnabled;
                    if (isEnabled)
                    {
                        ActiveBodySprite.Visible = false;
                        ActiveBodySprite = _wingsBodySprite;
                        ActiveBodySprite.Visible = true;
                    }
                    //GD.Print($"Jump upgrade set to: {isEnabled}");
                    break;
                case Config.UpgradeKey.ShootFront:
                    FrontShooterUpgradeEnabled = isEnabled;
                    _frontShooter.FrontShooterEnabled = isEnabled;
                    if (isEnabled)
                    {
                        _frontShooter.SetIdleAnimationName(AnimationNameShotgunIdleDefault);
                        _frontShooter.SetShootAnimationName(AnimationNameShotgunShootDefault);
                        ActiveBodySprite.Visible = false;
                        ActiveBodySprite = _shotgunBodySprite;
                        ActiveBodySprite.Visible = true;
                    }
                    //GD.Print($"Frontshooter upgrade set to: {isEnabled}");
                    break;
                case Config.UpgradeKey.ShootUp:
                    UpShooterUpgradeEnabled = isEnabled;
                    _upShooter.UpShooterEnabled = isEnabled;
                    if (isEnabled)
                    {
                        _frontShooter.SetIdleAnimationName(AnimationNameShotgunIdleMutationOne);
                        _frontShooter.SetShootAnimationName(AnimationNameShotgunShootMutationOne);
                        ActiveBodySprite.Visible = false;
                        ActiveBodySprite = _burbBodySprite;
                        ActiveBodySprite.Visible = true;
                    }
                    //GD.Print($"Upshooter upgrade set to: {isEnabled}");
                    break;
                case Config.UpgradeKey.Melee:
                    MeleeUpgradeEnabled = isEnabled;
                    _activatedMelee.MeleeEnabled = isEnabled;
                    if (isEnabled)
                    {
                        _frontShooter.SetIdleAnimationName(AnimationNameShotgunIdleMutationTwo);
                        _frontShooter.SetShootAnimationName(AnimationNameShotgunShootMutationTwo);
                        _upShooter.IsMutated = true;
                        ActiveBodySprite.Visible = false;
                        ActiveBodySprite = _meleeBodySprite;
                        ActiveBodySprite.Visible = true;
                    }
                    //GD.Print($"Melee upgrade set to: {isEnabled}");
                    break;
                default:
                    GD.PushError($"Invalid upgrade key: {upgradeKey}");
                    break;
            }
        }

        private void PlayMeleeSound1()
        {
            AudioManager.Instance.PlayMeleeSound1();
        }

        private void PlayMeleeSound2()
        {
            AudioManager.Instance.PlayMeleeSound2();
        }

        private void PlayMeleeSound3()
        {
            AudioManager.Instance.PlayMeleeSound3();
        }

        private void Die()
        {
            AudioManager.Instance.KillEngineSound();
            IsActive = false;
            List<Node> colliders = PhysicsUtils.Get2DColliders(this);
            PhysicsUtils.Disable2DColliders(colliders);
            PhysicsUtils.Disable2DPhysics(this);
            PlayDeathAnimation();
        }

        private void PlayDeathAnimation()
        {
            AudioManager.Instance.PlayHitSound();
            AudioManager.Instance.PlayRaimoDeathSound();
            _playerAnimationPlayer.Play("Death");
        }

        /// <summary>
        /// Use this method to delete the player object. It will disconnect all signals and then destroys the object.
        /// </summary>
        public void Destroy()
        {
            IsActive = false;
            QueueFree();
        }

        #region Signals

        private void ConnectSignals()
        {
            _hitbox.AreaEntered += OnHitboxAreaEntered;
            _playerAnimationPlayer.AnimationFinished += OnPlayerAnimationFinished;
        }

        private void DisconnectSignals()
        {
            try
            {
                _hitbox.AreaEntered -= OnHitboxAreaEntered;
                _playerAnimationPlayer.AnimationFinished -= OnPlayerAnimationFinished;
            }
            catch (Exception e)
            {
                GD.Print("Signals are already disconnected. Ignore.");
            }
        }

        private void OnPlayerAnimationFinished(StringName animName)
        {
            switch (animName)
            {
                case "Death":
                    SignalBus.Instance.EmitSignal(SignalBus.SignalName.EntityDeath, this);
                    return;
            }
        }

        private void OnHitboxAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Damager"))
            {
                Die();
            }
        }

        #endregion
    }
}
