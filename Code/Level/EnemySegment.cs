// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Enemy Segment contains a single enemy encounter within the level. It activates all enemies in the encounter when
    /// player crosses the entry checkpoint and after crossing the exit checkpoint, it will update that as the new
    /// spawn point for the player. All enemies must be placed under the "enemies" node and must inherit from base
    /// class Enemy.cs
    /// NOTE: When placing exit checkpoint in editor, make sure it's far enough from the last enemy so that the player does
    /// not see the enemies despawning on screen as there's no check to guard against that.
    /// </summary>
    public partial class EnemySegment : Node2D
    {
        private Area2D _entryCheckPoint;
        private Area2D _exitCheckPoint;

        private PackedScene _enemiesScene;
        private Node2D _enemies;
        private Vector2 _enemiesPosition;

        private bool _isSegmentActivated;

        public override void _Ready()
        {
            if ((_enemies = GetNode<Node2D>("Enemies")) == null)
            {
                GD.PushError($"Error: Enemy node not found at {this.Name}");
            }
            
            _entryCheckPoint = GetNode<Area2D>("EntryCheckPoint");
            _exitCheckPoint = GetNode<Area2D>("ExitCheckPoint");

            _entryCheckPoint.BodyEntered += OnCheckPointEntered;
            _exitCheckPoint.BodyEntered += OnExitCheckpointEntered;
            SignalBus.Instance.EntityDeath += OnEntityDeath;
            SignalBus.Instance.GameOver += OnGameOver;
            if (Config.DebugMode.SignalConnections) GD.Print($"'{GetPath()}' started listening to SignalBus signal 'EntityDeath'.");
            PackEnemiesScene();
            // Resetting enemies here is not strictly mandatory, but it makes the level look nicer and ensures all enemies
            // are in their default place and state when the level loads for the first time.
            CallDeferred(nameof(ResetEnemies));
        }

        public override void _ExitTree()
        {
            _entryCheckPoint.BodyEntered -= OnCheckPointEntered;
            _exitCheckPoint.BodyEntered -= OnExitCheckpointEntered;
            SignalBus.Instance.EntityDeath -= OnEntityDeath;
            SignalBus.Instance.GameOver -= OnGameOver;
        }
        
        // Called when player runs out of lives and is moved back to level start.
        private void OnGameOver()
        {
            GD.Print("Game Over. Resetting enemies.");
            CallDeferred(nameof(ResetEnemies));
        }
        
        // Called when player dies but still has lives left. 
        private void OnEntityDeath(Node node)
        {
            if (node is Player && _isSegmentActivated)
            {
                GD.Print("Player died. Resetting enemies.");
                _isSegmentActivated = false;
                ResetEnemies();
            }
        }
        
        
        /// <summary>
        /// Prepares the entire enemy segment along with child nodes (enemies) by packing it into one scene.
        /// </summary>
        private void PackEnemiesScene()
        {
            _enemiesPosition = _enemies.GlobalPosition;
            _enemies.GetParent().RemoveChild(_enemies);
            foreach (var child in _enemies.GetChildren())
            {
                child.SetOwner(_enemies);
            }

            _enemiesScene = new PackedScene();
            _enemiesScene.Pack(_enemies);
            _enemies.QueueFree();
        }

        /// <summary>
        /// Resets all enemies in the segment. Use CallDeferred to call this method to avoid clashing with physics updates.
        /// </summary>
        private void ResetEnemies()
        {
            RemoveEnemies();
            SpawnEnemies();
        }

        private void RemoveEnemies()
        {
            if (IsInstanceValid(_enemies))
            {
                GD.Print("Disposing of old enemies.");
                _enemies.QueueFree();
            }
        }

        private void SpawnEnemies()
        {
            _enemies = _enemiesScene.Instantiate<Node2D>();
            AddChild(_enemies);
            _enemies.GlobalPosition = _enemiesPosition;
            GD.Print("Enemies have been reset.");
        }

        private void OnExitCheckpointEntered(Node2D body)
        {
            if (body is Player)
            {
                SignalBus.Instance.EmitSignal(SignalBus.SignalName.PlayerSpawnPointChanged,
                    _exitCheckPoint.GetGlobalPosition());
                _isSegmentActivated = false;
                RemoveEnemies();
            }
        }

        private void OnCheckPointEntered(Node2D body)
        {
            if (body is Player)
            {
                _isSegmentActivated = true;
                GD.Print($"Player entered {Name}.");
            }
        }
    }
}
