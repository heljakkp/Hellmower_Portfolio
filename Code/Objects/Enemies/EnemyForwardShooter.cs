// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// A generic script that can be used to give a weapon for the enemy which shoots a project directly forward.
    /// </summary>
    public partial class EnemyForwardShooter : Node2D
    {
        [Export] private PackedScene _bulletScene;
        [Export] private float _firingInterval;
        [Export] private Node2D _bulletSpawnPoint;
        [Export] private AudioStreamPlayer2D _fireSound;
        
        public bool IsActive {get; set;}

        private float _firingTimer = 0;
        private bool _canShoot = true;
        

        public override void _Process(double delta)
        {
            if (IsActive)
            {
                CheckTimer(delta);
                Shoot();
            }
         
            base._Process(delta);
        }

        private void Shoot()
        {
            if (_canShoot)
            {
                Node2D bulletInstance = _bulletScene.Instantiate<Node2D>();
                bulletInstance.Position = _bulletSpawnPoint.GlobalPosition;
                GetParent().AddChild(bulletInstance);
                _firingTimer = 0;
                _canShoot = false;
                _fireSound.Play();
            }

        }

        private void CheckTimer(double delta)
        {
            if (_firingTimer < _firingInterval)
            {
                _firingTimer += (float)delta;
            }
            if (_firingTimer >= _firingInterval && !_canShoot)
            {
                _canShoot = true;
            }
        }
    }
}