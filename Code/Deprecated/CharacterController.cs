using Godot;
using Godot.Collections;
using System;

namespace Hellmower
{
	public partial class CharacterController : CharacterBody2D
	{
		[Export] public float BaseSpeed = 100.0f;
		[Export] public float MovementSpeed = 50.0f;
		[Export] public float JumpVelocity = -400.0f;
		[Export] public float BoostSpeed = 200.0f;

		[Export] public Area2D GroundSensor;
		[Export] public Timer BoostTimer;
		[Export] public float BoostDuration = 0.25f;

		[Export] public RigidBody2D FrontWheel;
		[Export] public GrooveJoint2D FrontJoint;
		[Export] public RigidBody2D RearWheel;
		[Export] public GrooveJoint2D RearJoint;

		private Vector2 _velocity;
		private float _currentSpeed;

		private bool _isOnGround = false;
		private bool _isJumping = false;
		private bool _isBoosting = false;
		private Array<Node2D> _groundBodies = new Array<Node2D>();

		private Area2D _hitbox;

		public override void _Ready()
		{
			GroundSensor.BodyEntered += OnGroundSensorBodyEntered;
			GroundSensor.BodyExited += OnGroundSensorBodyExited;
			BoostTimer.Timeout += OnBoostTimerTimeout;
			BoostTimer.WaitTime = BoostDuration;
			_currentSpeed = BaseSpeed;
			_hitbox = GetNode<Area2D>("Hitbox");
			_hitbox.AreaEntered += OnHitboxAreaEntered;
		}

		public override void _ExitTree()
		{
			GroundSensor.BodyEntered -= OnGroundSensorBodyEntered;
			GroundSensor.BodyExited -= OnGroundSensorBodyExited;
			BoostTimer.Timeout -= OnBoostTimerTimeout;
			_hitbox.AreaEntered -= OnHitboxAreaEntered;
		}

		private void OnHitboxAreaEntered(Area2D area)
        {
            Die();
        }

        private void OnBoostTimerTimeout()
		{
			_isBoosting = false;
			_currentSpeed = BaseSpeed;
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
				GD.Print("entered" + body.Name);
			}
		}

		private void OnGroundSensorBodyExited(Node2D body)
		{
			if (body.IsInGroup("Ground"))
			{
				GD.Print("exited" + body.Name);
				if (_groundBodies.Contains(body))
				{
					_groundBodies.Remove(body);
				}
				if (_groundBodies.Count == 0)
				{
					GD.Print("in air");
					_isOnGround = false;
				}

			}
		}

		public float GetCurrentSpeed()
		{
			return _currentSpeed;
		}

		public override void _PhysicsProcess(double delta)
		{
			_velocity = Velocity;
			AddGravity(delta);
			GetInput();
			Velocity = _velocity;
			MoveAndSlide();
			MoveTires();
		}

		private void GetInput()
		{
			// Handle Jump.
			if (Input.IsActionJustPressed("jump") && _isOnGround)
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

			if (Input.IsActionJustPressed("boost"))
			{
				Boost();
			}
		}

		private void Jump()
		{
			_velocity.Y = JumpVelocity;
			_isOnGround = false;
			GD.Print("jumping");
			//_isJumping = true;
		}

		private void Boost()
		{
			if (!_isBoosting)
			{
				_currentSpeed += BoostSpeed;
				_isBoosting = true;
				BoostTimer.Start();
			}
		}

		private void AddGravity(double delta)
		{
			if (_isOnGround)
			{
				_velocity.Y = 0;
			}
			else
			{
				_velocity += GetGravity() * (float)delta;
			}
		}

		private void MoveTires()
		{
			if (!_isOnGround)
			{
				FrontWheel.ApplyForce(Vector2.Up);
				RearWheel.ApplyForce(Vector2.Up);
			}
		}
		public void Die()
		{
			GD.Print("Oh no. I die.");
			this.QueueFree();
		}
	}

}