
using Godot;

namespace Hellmower
{

	public partial class CameraController : Node2D
	{
		[Export] public Camera2D Camera;
		[Export] public CharacterBody2D Player;
		[Export] public Node2D _playerBoundaryLeft;
		[Export] public Node2D _playerBoundaryRight;
		[Export] public float CameraDamping;

		private Vector2 _cameraPosition;

		private CharacterController _characterController;

		private float _cameraSpeed;
		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			_characterController = GetNode<CharacterController>("%Player");
			_cameraSpeed = _characterController.GetCurrentSpeed();
		}

		public override void _PhysicsProcess(double delta)
		{
			AdjustCamera();
			RollCameraForward(delta);
		}

		private void RollCameraForward(double delta)
		{
			Vector2 _direction = Vector2.Right;
			float yDistance = Player.Position.Y - this.Position.Y;
			if (yDistance > 100)
			{
				_direction.Y += 0.2f;
			}
			if (yDistance < -100)
			{
				_direction.Y -= 0.2f;
			}
			_direction = _direction * _cameraSpeed * (float)delta;
			this.Position += _direction;
		}
		private void AdjustCamera()
		{
			if (Player.Position.X > _playerBoundaryRight.GlobalPosition.X)
			{
				_cameraSpeed += CameraDamping;
				GD.Print("Camera speeding up");
			}
			else if (Player.Position.X < _playerBoundaryLeft.GlobalPosition.X)
			{
				_cameraSpeed -= CameraDamping;
				GD.Print("Camera slowing down");
			}
			else
			{
				_cameraSpeed = _characterController.BaseSpeed;
			}
		}
	}
}
