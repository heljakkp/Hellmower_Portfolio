// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System;
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Behaviour double barreled shotgun used as player weapon. Both barrels can be emptied in quick succession,
    /// but loading takes time. The weapon reloads automatically when both barrels are empty. The first barrel is longer
    /// to reload, simulating opening the shotgun and the second is quicker to reload, simulating how once the gun
    /// is open, it's easy to plop in both shots.
    /// </summary>
    public partial class FrontShooter : Node2D
    {
        [Export] private Player _player;
        [Export]
        private Node2D _bulletSpawnPoint;

        [Export]
        private PackedScene _bulletScene;

        // Minimum time between consecutive shots.
        [Export]
        private float _firingInterval = 1f;

        // After gun is empty, how many seconds for the first shot to reload.
        [Export]
        private float _primaryReloadTime = 2.0f;

        // After first shot is reloaded, how many seconds until second shot is reloaded.
        [Export]
        private float _secondaryReloadTime = 1.0f;

        [Export]
        private Timer _firingIntervalTimer;

        [Export]
        private Timer _primaryReloadTimer;
        [Export] public AnimatedSprite2D ShotgunSprite;

        [Export]
        private Timer _secondaryReloadTimer;
        private string _idleAnimationName = "default";
        private string _shootAnimationName = "shoot";

        private bool _canShoot = true;

        // Hard coding for two barreled shotgun:
        private bool _chamberOneLoaded = true;
        private bool _chamberTwoLoaded = true;
        private bool _isLoading = false;

        private bool _frontShooterEnabled;

        public bool FrontShooterEnabled
        {
            get => _frontShooterEnabled;
            set
            {
                _frontShooterEnabled = value;
                Visible = value;
            }
        }

        public override void _Ready()
        {
            _firingIntervalTimer.Timeout += OnFiringIntervalTimerTimeout;
            _firingIntervalTimer.WaitTime = _firingInterval;
            _primaryReloadTimer.Timeout += OnPrimaryReloadTimerTimeout;
            _primaryReloadTimer.WaitTime = _primaryReloadTime;
            _secondaryReloadTimer.Timeout += OnSecondaryReloadTimerTimeout;
            _secondaryReloadTimer.WaitTime = _secondaryReloadTime;

            ShotgunSprite.AnimationFinished += OnShotgunAnimationFinished;

            if (_bulletScene == null || _bulletSpawnPoint == null)
            {
                GD.PrintErr("BulletScene or BulletSpawnPoint is not assigned in FrontShooter");
            }

            Visible = FrontShooterEnabled;
        }
        

        public override void _ExitTree()
        {
            _firingIntervalTimer.Timeout -= OnFiringIntervalTimerTimeout;
            _primaryReloadTimer.Timeout -= OnPrimaryReloadTimerTimeout;
            _secondaryReloadTimer.Timeout -= OnSecondaryReloadTimerTimeout;
        }

        public override void _Process(double delta)
        {
            if (Input.IsActionJustPressed("shoot") && _player.IsActive && FrontShooterEnabled && _canShoot)
            {
                Shoot();
            }
        }
        
        /// <summary>
        /// Sets the active idle animation for the shotgun sprite. This needs to match the animations configured in the
        /// shotgun sprite AnimatedSprite2D object in editor. 
        /// </summary>
        /// <param name="animationName">Name of the idle animation which needs to match the one set in editor</param>
        public void SetIdleAnimationName(string animationName)
        {
            if (ShotgunSprite.SpriteFrames.HasAnimation(animationName))
            {
                _idleAnimationName = animationName;
                GD.Print("Shotgun idle animation set to " + animationName);
                // Ensure the new idle animation starts playing immediately.
                ShotgunSprite.Play(_idleAnimationName);
            }
            else
            {
                GD.PrintErr($"Shotgun idle animation {animationName} does not exist.");
            }
        }
        
        /// <summary>
        /// Sets the active shooting animation for the shotgun sprite. This needs to match the animations configured in the
        /// shotgun sprite AnimatedSprite2D object in editor. 
        /// </summary>
        /// <param name="animationName">Name of the shooting animation which needs to match the one set in editor</param>
        public void SetShootAnimationName(string animationName)
        {
            if (ShotgunSprite.SpriteFrames.HasAnimation(animationName))
            {
                _shootAnimationName = animationName;
                GD.Print("Shotgun shooting animation set to " + animationName);
            }
            else
            {
                GD.PrintErr($"Shotgun shooting animation {animationName} does not exist.");
            }
        }
        

        private void Shoot()
        {
            FrontShooterBullet bulletInstance = _bulletScene.Instantiate<FrontShooterBullet>();
            if (bulletInstance != null)
            {
                bulletInstance.Position = _bulletSpawnPoint.GlobalPosition;
                GetTree().CurrentScene.AddChild(bulletInstance);
                ShotgunSprite.Play(_shootAnimationName);
                AudioManager.Instance.PlayShootSound1();

                // Always shoot from first chamber if it's loaded. Here the firing interval timer is used to control
                // the time between two consecutive shots. Shotgun is not yet reloaded.
                if (_chamberOneLoaded)
                {
                    _chamberOneLoaded = false;
                    _canShoot = false;
                    SignalBus.Instance.EmitSignal(
                        SignalBus.SignalName.ShotgunStateUpdated,
                        1,
                        -1.0f
                    );
                    //GD.Print("Chamber one shot");
                    // If there's still a shot in chamber two, start the interval timer, if it's empty the player has
                    // used the gun mid-reload and only the first shot has been loaded.
                    if (_chamberTwoLoaded)
                    {
                        _firingIntervalTimer.Start();
                    }
                    else
                    {
                        ReloadChamberOne();
                    }
                }
                // If chamber two is emptied, shotgun can no longer shoot and must be reloaded.
                else if (_chamberTwoLoaded)
                {
                    //GD.Print("Chamber two shot");
                    _chamberTwoLoaded = false;
                    _canShoot = false;
                    SignalBus.Instance.EmitSignal(
                        SignalBus.SignalName.ShotgunStateUpdated,
                        2,
                        -1.0f
                    );
                    ReloadChamberOne();
                }
                // Fallback scenario just in case. Here both chambers are empty but for some reason the gun hasn't been
                // loaded and the player can still shoot.This scenario should not happen unless there's an error.
                else
                {
                    GD.PrintErr(
                        "Shotgun was ready to fire but no shells loaded. This should not happen."
                    );
                    ReloadChamberOne();
                }
            }
            else
            {
                GD.PrintErr("Failed to instantiate BulletScene in FrontShooter");
            }
        }

        private void ReloadChamberOne()
        {
            AudioManager.Instance.PlayReloadSound3();
            // If chamber one reload is called while reload is still active, it means chamber two was mid-reload and
            // needs to be interrupted.
            if (_isLoading)
            {
                _secondaryReloadTimer.Stop();
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.ShotgunStateUpdated, 2, -2.0f);
            }
            _primaryReloadTimer.Start();
            _isLoading = true;
            SignalBus.Instance.EmitSignal(
                SignalBus.SignalName.ShotgunStateUpdated,
                1,
                _primaryReloadTime
            );
        }

        private void ReloadChamberTwo()
        {
            _secondaryReloadTimer.Start();
            _isLoading = true;
            SignalBus.Instance.EmitSignal(
                SignalBus.SignalName.ShotgunStateUpdated,
                2,
                _secondaryReloadTime
            );
        }
        
        [Obsolete("Method for old UI implementation. Use ReloadChamberOne() instead")]
        private void ReloadShotgun()
        {
            // Reload starts when both chambers are empty. If chamber one is empty, begin longer reload time to simulate
            // opening the shotgun.
            if (!_chamberOneLoaded)
            {
                _primaryReloadTimer.Start();
                // Player has interrupted loading and shot the first chamber mid-load. Stop secondary loading. Signal
                // UI to set chamber 2 as empty.
                if (_isLoading)
                {
                    _secondaryReloadTimer.Stop();
                    SignalBus.Instance.EmitSignal(
                        SignalBus.SignalName.ShotgunStateUpdated,
                        2,
                        -2.0f
                    );
                }
                _isLoading = true;
                SignalBus.Instance.EmitSignal(
                    SignalBus.SignalName.ShotgunStateUpdated,
                    1,
                    _primaryReloadTime
                );
            }
            // Here chamber one has been loaded, and its timeout method calls the reload method again.
            else if (!_chamberTwoLoaded)
            {
                _secondaryReloadTimer.Start();
                _isLoading = true;
                SignalBus.Instance.EmitSignal(
                    SignalBus.SignalName.ShotgunStateUpdated,
                    2,
                    _secondaryReloadTime
                );
            }
        }

        #region Signals

        private void OnFiringIntervalTimerTimeout()
        {
            _canShoot = true;
            _firingIntervalTimer.Stop();
        }

        private void OnPrimaryReloadTimerTimeout()
        {
            // Chamber one loaded.
            AudioManager.Instance.PlayReloadSound1();
            _canShoot = true;
            _chamberOneLoaded = true;
            _primaryReloadTimer.Stop();
            ReloadChamberTwo();
        }

        private void OnSecondaryReloadTimerTimeout()
        {
            // Chamber two loaded.
            AudioManager.Instance.PlayReloadSound2();
            _secondaryReloadTimer.Stop();
            _canShoot = true;
            _chamberTwoLoaded = true;
            _isLoading = false;
        }
        
        /// <summary>
        /// After any non-looping animation finishes, shotgun will revert back to idle animation.
        /// </summary>
        private void OnShotgunAnimationFinished()
        {
            ShotgunSprite.Play(_idleAnimationName);
        }

        #endregion
    }
}
