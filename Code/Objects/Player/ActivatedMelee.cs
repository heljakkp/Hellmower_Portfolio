// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Controls the player's claw attack.
    /// </summary>
    public partial class ActivatedMelee : Node2D
    {
        [Export] private Player _player;
        [Export] public Timer MeleeTimer;

        [Export] public AnimationPlayer MeleeAnimationPlayer;

        [Export] public DamageComponent MeleeDamageComponent;

        private bool _meleeReady = true;
        public bool MeleeEnabled;

        public override void _Ready()
        {
            MeleeTimer.Timeout += OnMeleeTimerTimeout;
            MeleeDamageComponent.Visible = false;
        }

        public override void _ExitTree()
        {
            MeleeTimer.Timeout -= OnMeleeTimerTimeout;
        }

        private void OnMeleeTimerTimeout()
        {
            _meleeReady = true;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (Input.IsActionPressed("melee") && _player.IsActive && MeleeEnabled && _meleeReady)
            {
                MeleeAnimationPlayer.Play("MeleeAttack");
                _meleeReady = false;
                MeleeTimer.Start();
            }
        }
    }
}