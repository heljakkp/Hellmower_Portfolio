// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using System;
using Godot;

namespace Hellmower
{
    /// <summary>
    /// CameraControl is responsible for moving the camera forward at a set speed, and adjusting that
    /// speed based on the player's position. It will keep the player within bounds (horizontal and vertical) that
    /// are set in the editor.
    /// </summary>
    public partial class CameraControl : Node2D
    {
        // Player export used for testing and debugging purposes only.
        [Export] public Player Player;
        
        // Base speed which camera uses to roll forward while player is within bounds. Ideally this should not be 
        // slower than player base movement speed to avoid camera drifting ahead of player.
        [Export] public float CameraBaseSpeed = 120.0f;
        // Acceleration and deceleration are separate as left and right boundaries in Hellmower behave differently.
        [Export] public float CameraAcceleration = 20.0f;
        [Export] public float CameraDeceleration = 10.0f;
        
        // Tolerances define a dead zone around the boundary point where camera starts to accelerate/decelerate.
        // Adjust these to create smoother camera clamping.
        [Export] public float LeftTolerance = 30.0f;
        [Export] public float RightTolerance = 75.0f;
        [Export] public float VerticalTolerance = 50.0f;

        [Export] public float MaxVerticalSpeed = 20.0f;
        [Export] public float VerticalAcceleration = 1.0f;
        
        private Vector2 _cameraVerticalDirection;

        private Node2D _boundaryLeft;
        private Node2D _boundaryRight;
        private Node2D _boundaryUp;
        private Node2D _boundaryDown;

        private float _currentCameraSpeed;
        private float _currentVerticalSpeed;

        public enum CameraState
        {
            Idle = 0,
            FollowingPlayer,
        }

        private enum HorizontalMode
        {
            Normal,
            CatchUpRight,
            CatchUpLeft
        }

        private HorizontalMode _hMode = HorizontalMode.Normal;

        private enum VerticalMode
        {
            Normal,
            AdjustUp,
            AdjustDown,
        }

        private VerticalMode _vMode = VerticalMode.Normal;

        public CameraState CamState;


        public override void _Ready()
        {
            _currentCameraSpeed = CameraBaseSpeed;

            _boundaryLeft = GetNode<Node2D>("BoundaryLeft");
            _boundaryRight = GetNode<Node2D>("BoundaryRight");
            _boundaryUp = GetNode<Node2D>("BoundaryUp");
            _boundaryDown = GetNode<Node2D>("BoundaryDown");

            CamState = CameraState.Idle;
        }

        public void UpdatePlayerReference()
        {
            try
            {
                Player = GameManager.Instance.Player;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private void OnPlayerScreenExit()
        {
            MoveCameraToPosition(Player.GlobalPosition + 200 * Vector2.Right);
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!IsInstanceValid(Player))
            {
                CamState = CameraState.Idle;
            }

            switch (CamState)
            {
                case CameraState.Idle:
                    return;
                case CameraState.FollowingPlayer:
                    FollowPlayer(delta);
                    return;
            }
        }

        private void FollowPlayer(double delta)
        {
            if (Player.IsActive)
            {
                AdjustHorizontalSpeed();
                AdjustVertical(delta);
                RollCameraForward(delta);
            }
        }


        private void AdjustHorizontalSpeed()
        {
            float playerSpeed = Player.PlayerController.GetCurrentSpeed();
            float playerX = Player.GlobalPosition.X;
            float leftX = _boundaryLeft.GlobalPosition.X;
            float rightX = _boundaryRight.GlobalPosition.X;

            // Define camera state transitions
            switch (_hMode)
            {
                case HorizontalMode.Normal:
                    if (playerX >= rightX)
                    {
                        _hMode = HorizontalMode.CatchUpRight; // Player is ahead of right boundary.
                    }
                    else if (playerX <= leftX)
                    {
                        _hMode = HorizontalMode.CatchUpLeft; // Player falls behind left boundary.
                    }
                    break;
                case HorizontalMode.CatchUpRight:
                    if (playerX <= rightX)
                    {
                        _hMode = HorizontalMode.Normal; // Player is back in range
                    }
                    break;
                case HorizontalMode.CatchUpLeft:
                    if (playerX >= leftX)
                    {
                        _hMode = HorizontalMode.Normal; // Player is back in range
                    }
                    break;
            }

            // State behaviours
            switch (_hMode)
            {
                case HorizontalMode.Normal:
                    UpdateNormal(playerSpeed);
                    break;
                case HorizontalMode.CatchUpRight:
                    UpdateCatchUpRight(playerSpeed);
                    break;
                case HorizontalMode.CatchUpLeft:
                    UpdateCatchUpLeft(playerSpeed);
                    break;
            }
        }

        private void UpdateNormal(float playerSpeed)
        {
            _currentCameraSpeed = Mathf.MoveToward(
                _currentCameraSpeed,
                CameraBaseSpeed,
                CameraAcceleration
            );
        }

        private void UpdateCatchUpRight(float playerSpeed)
        {
            float dist = Player.GlobalPosition.X - _boundaryRight.GlobalPosition.X;

            // Within tolerance, accelerate toward player speed and overshoot slightly to creep player back to bounds
            if (dist < RightTolerance)
            {
                _currentCameraSpeed = Mathf.MoveToward(
                    _currentCameraSpeed,
                    playerSpeed + CameraAcceleration,
                    CameraAcceleration
                );
            }
            // Beyond tolerance, clamp to player speed + slight overshoot
            else
            {
                _currentCameraSpeed = playerSpeed + CameraAcceleration;
            }
        }

        private void UpdateCatchUpLeft(float playerSpeed)
        {
            float dist = _boundaryLeft.GlobalPosition.X - Player.GlobalPosition.X;

            // Within tolerance, slow down toward player speed
            if (dist < LeftTolerance)
            {
                _currentCameraSpeed = Mathf.MoveToward(
                    _currentCameraSpeed,
                    playerSpeed,
                    CameraDeceleration
                );
            }
            // Beyond tolerance, clamp to player speed and creep player slowly back to tolerance.
            else
            {
                _currentCameraSpeed = playerSpeed - CameraDeceleration;
            }
        }

        private void RollCameraForward(double delta)
        {
            Vector2 direction = Vector2.Right;

            direction = direction * _currentCameraSpeed * (float)delta;
            GlobalPosition += direction;
        }

        private void AdjustVertical(double delta)
        {
            float verticalPosition = Player.GlobalPosition.Y;
            float upperBound = _boundaryUp.GlobalPosition.Y;
            float lowerBound = _boundaryDown.GlobalPosition.Y;

            // Define state transitions
            switch (_vMode)
            {
                case VerticalMode.Normal:
                    if (verticalPosition < upperBound) // Player is above upper boundary, adjust upwards
                    {
                        _vMode = VerticalMode.AdjustUp;
                    }
                    else if (verticalPosition > lowerBound) // Player is below lower boundary, adjust down
                    {
                        _vMode = VerticalMode.AdjustDown;
                    }
                    break;
                case VerticalMode.AdjustUp:
                    if (verticalPosition >= upperBound + VerticalTolerance) // Player is back in bounds
                    {
                        _vMode = VerticalMode.Normal; 
                    }
                    break;
                case VerticalMode.AdjustDown:
                    if (verticalPosition <= lowerBound - VerticalTolerance) // Player is back in bounds
                    {
                        _vMode = VerticalMode.Normal;
                    }
                    break;
            }

            // State behaviours
            switch (_vMode)
            {
                case VerticalMode.Normal:
                    UpdateVerticalNormal(delta);
                    break;
                case VerticalMode.AdjustUp:
                    UpdateVerticalAdjustUp(delta);
                    break;
                case VerticalMode.AdjustDown:
                    UpdateVerticalAdjustDown(delta);
                    break;
            }
        }

        private void UpdateVerticalNormal(double delta)
        {
            _currentVerticalSpeed = Mathf.MoveToward(_currentVerticalSpeed, 0, VerticalAcceleration);
            if (Mathf.Abs(_currentVerticalSpeed) < 0.1f)
            {
                _currentVerticalSpeed = 0;
                _cameraVerticalDirection = Vector2.Zero;
                return;
            }
            Vector2 direction = _cameraVerticalDirection * _currentVerticalSpeed * (float)delta;
            GlobalPosition += direction;
        }

        private void UpdateVerticalAdjustUp(double delta)
        {
            _cameraVerticalDirection = Vector2.Up;
            _currentVerticalSpeed = Mathf.MoveToward(_currentVerticalSpeed, MaxVerticalSpeed, VerticalAcceleration);
            Vector2 direction = _cameraVerticalDirection * _currentVerticalSpeed * (float)delta;
            GlobalPosition += direction;
        }

        private void UpdateVerticalAdjustDown(double delta)
        {
            _cameraVerticalDirection = Vector2.Down;
            _currentVerticalSpeed = Mathf.MoveToward(_currentVerticalSpeed, MaxVerticalSpeed, VerticalAcceleration);
            Vector2 direction = _cameraVerticalDirection * _currentVerticalSpeed * (float)delta;
            GlobalPosition += direction;
        }

        public void MoveCameraToPosition(Vector2 position, float timeInSeconds = 1.0f)
        {
            Tween cameraMovementTween = CreateTween();
            cameraMovementTween.TweenProperty(this, "global_position", position, timeInSeconds);
        }
    }
}