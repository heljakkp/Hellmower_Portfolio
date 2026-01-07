// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Controls the shotgun blast emanating from the gun.
    /// </summary>
    public partial class FrontShooterBullet : Node2D
    {
        [Export] public float BulletSpeed = 400f;
        [Export] public DamageComponent BulletDamageComponent;

        [Export] public Vector2 Direction = Vector2.Right;


        [Export] private Area2D _damageArea;
        [Export] private float _maxDistance = 200.0f;
        [Export] private Light2D _blastLight;
        [Export] private Light2D _muzzleFlash;
        [Export] private float _muzzleFlashDuration = 0.2f;
        [Export] private float _blastLightMaxScale = 1.0f;
        [Export] private float _blastLightScaleSpeed = 1.0f;

        [Export] private bool _enemiesStopBlast;
        
        private Vector2 _velocity;
        private float _muzzleFlashDurationTimer = 0.0f;
        
        

        public override void _Ready()
        {
            BulletDamageComponent.DamageArea.BodyEntered += OnBodyEntered;
            BulletDamageComponent.DamageArea.AreaEntered += OnAreaEntered;
            Tween muzzleFlashTween = CreateTween();
            muzzleFlashTween.TweenProperty(_muzzleFlash, "energy", 0.0f, _muzzleFlashDuration);
        }

        public override void _ExitTree()
        {
            BulletDamageComponent.DamageArea.BodyEntered -= OnBodyEntered;
            BulletDamageComponent.DamageArea.AreaEntered -= OnAreaEntered;
        }

        public override void _PhysicsProcess(double delta)
        {
        }

        public override void _Process(double delta)
        {
            MoveShotgunBlast(delta);
            ExpandBlastLight(delta);
            _muzzleFlashDurationTimer += (float)delta;
            if (_muzzleFlashDurationTimer >= _muzzleFlashDuration)
            {
                _muzzleFlash.Visible = false;
            }
        }

        private void MoveShotgunBlast(double delta)
        {
            _velocity = Direction * BulletSpeed * (float)delta;
            _damageArea.Position += _velocity;
            if (_damageArea.Position.X > _maxDistance)
            {
                QueueFree();
            }
        }

        private void ExpandBlastLight(double delta)
        {
            if (_blastLight.Scale.X < _blastLightMaxScale)
            {
                _blastLight.Scale += _blastLight.Scale * _blastLightScaleSpeed * (float)delta;
            }
            else
            {
                _blastLight.Visible = false;
            }
        }


        #region Signals
        
        
        /// <summary>
        /// This method determines if the shotgun blast can travel through multiple enemies or does it stop immediately
        /// after it hits an enemy.
        /// </summary>
        /// <param name="area">Collider which entered the damage area assigned to this object.</param>
        private void OnAreaEntered(Area2D area)
        {
            if (_enemiesStopBlast || area.IsInGroup("ShotgunBlocker"))
            {
                if (area.IsInGroup("Hitbox") || area.IsInGroup("ShotgunBlocker"))
                {
                    QueueFree();
                }
            }
        }

        private void OnBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Ground"))
            {
                QueueFree();
            }
        }

        #endregion
    }
}