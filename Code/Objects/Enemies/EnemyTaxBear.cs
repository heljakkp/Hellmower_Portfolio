// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower
{
    /// <summary>
    /// Specific behaviour for the enemy of type TaxBear.
    /// </summary>
    public partial class EnemyTaxBear : Enemy
    {
        [Export]
        private EnemyForwardShooter _forwardShooter;

        public override void _Die()
        {
            AudioManager.Instance.PlayHitSound();
            AudioManager.Instance.PlayEnemyDeathSound2();
            _forwardShooter.IsActive = false;
            base._Die();
        }

        public override void _EnemyActivated()
        {
            _forwardShooter.IsActive = true;
        }
    }
}
