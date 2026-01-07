// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;
using Godot.Collections;

namespace Hellmower
{
    /// <summary>
    /// Handles the movement and attack controls of the player character. Needs a reference to a CharacterBody2D which
    /// contains the player physics body.
    /// </summary>
    public partial class PlayerController : Node2D
    {
        [Export] public Player PlayerBody;
        [Export] public float BaseSpeed = 100.0f;
        [Export] public float MovementSpeed = 50.0f;
        [Export] private float _jumpVelocity = -400.0f;
        [Export] private float _boostSpeed = 200.0f;
        [Export] private float _boostDuration = 0.25f;
        [Export] private float _boostCooldown = 1.0f;

        [Export] private Timer _boostTimer;
        [Export] private Timer _boostCooldownTimer;
        [Export] private Area2D _groundSensor;

        [Export] private RigidBody2D _rearWheel;
        [Export] private RigidBody2D _frontWheel;


        private Vector2 _velocity;
        private float _currentSpeed = 100.0f;
        private bool _isOnGround = false;
        private bool _isJumping = false;
        private bool _canBoost = true;

        public bool JumpUpgradeEnabled;
        public bool IsBoosting { get; set; } = false;
        private Array<Node2D> _groundBodies = new Array<Node2D>();


        public override void _Ready()
        {
            _groundSensor.BodyEntered += OnGroundSensorBodyEntered;
            _groundSensor.BodyExited += OnGroundSensorBodyExited;
            _boostTimer.Timeout += OnBoostTimerTimeout;
            _boostTimer.WaitTime = _boostDuration;
            _boostCooldownTimer.Timeout += OnBoostCooldownTimerTimeout;
            _boostCooldownTimer.WaitTime = _boostCooldown;
            _currentSpeed = BaseSpeed;
        }

        public override void _ExitTree()
        {
            _groundSensor.BodyEntered -= OnGroundSensorBodyEntered;
            _groundSensor.BodyExited -= OnGroundSensorBodyExited;
            _boostTimer.Timeout -= OnBoostTimerTimeout;
            _boostCooldownTimer.Timeout -= OnBoostCooldownTimerTimeout;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (PlayerBody.IsActive)
            {
                _velocity = PlayerBody.Velocity;
                AddGravity(delta);
                GetInput();
                PlayerBody.Velocity = _velocity;
                PlayerBody.MoveAndSlide();
                MoveTires();
            }
        }

        private void GetInput()
        {
            if (Input.IsActionJustPressed("jump") && JumpUpgradeEnabled && _isOnGround)
            {
                Jump();
            }

            Vector2 direction = Input.GetVector("decelerate", "accelerate", "ui_up", "ui_down");
            if (direction != Vector2.Zero)
            {
                _velocity.X = _currentSpeed + (direction.X * MovementSpeed);
            }
            else
            {
                _velocity.X = _currentSpeed;
            }

            if (Input.IsActionJustPressed("boost") && _canBoost)
            {
                Boost();
            }
        }

        // Environmental
        private void AddGravity(double delta)
        {
            if (_isOnGround)
            {
                _velocity.Y = 0;
            }
            else
            {
                _velocity += PlayerBody.GetGravity() * (float)delta;
            }
        }

        private void MoveTires()
        {
            if (!_isOnGround)
            {
                _frontWheel.ApplyForce(Vector2.Up);
                _rearWheel.ApplyForce(Vector2.Up);
            }
        }

        #region PlayerActions

        private void Jump()
        {
            _velocity.Y = _jumpVelocity;
            _isOnGround = false;
            AudioManager.Instance.PlayJumpSound();
        }

        private void Boost()
        {
            if (!IsBoosting)
            {
                _currentSpeed += _boostSpeed;
                IsBoosting = true;
                _canBoost = false;
                _boostTimer.Start();
                _boostCooldownTimer.Start();
                AudioManager.Instance.PlayBoostSound();
            }
        }

        #endregion


        public float GetCurrentSpeed()
        {
            return _velocity.X;
        }

        #region Signals

        private void OnBoostTimerTimeout()
        {
            IsBoosting = false;
            _currentSpeed = BaseSpeed;
        }

        private void OnBoostCooldownTimerTimeout()
        {
            _canBoost = true;
        }

        private void OnGroundSensorBodyEntered(Node2D body)
        {
            if (body.IsInGroup("Ground"))
            {
                _isOnGround = true;
                _isJumping = false;
                if (!_groundBodies.Contains(body))
                {
                    _groundBodies.Add(body);
                }
            }
        }

        private void OnGroundSensorBodyExited(Node2D body)
        {
            if (body.IsInGroup("Ground"))
            {
                if (_groundBodies.Contains(body))
                {
                    _groundBodies.Remove(body);
                }

                if (_groundBodies.Count == 0)
                {
                    _isOnGround = false;
                }
            }
        }

        #endregion
    }
}
