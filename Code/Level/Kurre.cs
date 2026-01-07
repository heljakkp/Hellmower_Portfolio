// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).
using Godot;

namespace Hellmower
{
    /// <summary>
    /// Manages a single specific entity at the end of the last level for some flavor. 
    /// </summary>
    public partial class Kurre : Node2D
    {
        [Export] private Area2D _trigger;
        [Export] private AnimatedSprite2D _sprite;
        [Export] private Node2D _endPoint;
        private Player _player;
        private float _distanceToPlayer = 300;
        private bool _isTriggered = false;
        private bool _isRunning = false;
        private float _idleRunSpeedModifier = 50.0f;

        public override void _Ready()
        {
            base._Ready();
            _trigger = GetNode<Area2D>("Trigger");
            _trigger.AreaEntered += OnAreaEntered;
        }

        public override void _Process(double delta)
        {
            base._Process(delta);
            
            if (_isTriggered)
            {
                float dist = GlobalPosition.X - _player.GlobalPosition.X;
                if (dist < _distanceToPlayer)
                {
                    _isTriggered = false;
                    _isRunning = true;
                    
                }
                else
                {
                    GlobalPosition += Vector2.Right * _idleRunSpeedModifier * (float)delta;
                }
                
            }

            if (_isRunning)
            {
                GlobalPosition = _player.GlobalPosition + Vector2.Right * _distanceToPlayer;
                if (GlobalPosition.X > _endPoint.GlobalPosition.X)
                {
                    Visible = false;
                }
            }
        }

        private void OnAreaEntered(Area2D area)
        {
            if (area.IsInGroup("Player"))
            {
                
                GD.Print("Kurre activated");
                _player = GameManager.Instance.Player;
                _isTriggered = true;
            }
        }
    }
}