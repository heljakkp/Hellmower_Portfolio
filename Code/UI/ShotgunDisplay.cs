// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

namespace Hellmower.Ui
{
    /// <summary>
    /// Manages the UI element for shotgun shells and reload animation. Coupled to the shotgun logic through
    /// ShotgunStateUpdated signal.
    /// </summary>
    public partial class ShotgunDisplay : HBoxContainer
    {
        private TextureRect _chamberOne;
        private TextureRect _chamberTwo;
        
        private AnimationPlayer _reloadAnimationPlayer;
        private AnimationPlayer _shellAnimationPlayer;
        

        #region Animation name string constants

        private const string AnimationReset = "RESET";
        private const string AnimationChamberOneEmptying = "chamber_one_emptying";
        private const string AnimationChamberTwoEmptying = "chamber_two_emptying";
        private const string AnimationChamberOneReload = "chamber_one_reload";
        private const string AnimationChamberTwoReload = "chamber_two_reload";
        private const string AnimationChamberTwoSpentState = "chamber_two_spentstate";

        #endregion

        public override void _Ready()
        {
            _chamberOne = GetNode<TextureRect>("ChamberOne");
            _chamberTwo = GetNode<TextureRect>("ChamberTwo");
            _reloadAnimationPlayer = GetNode<AnimationPlayer>("ReloadAnimationPlayer");
            _shellAnimationPlayer = GetNode<AnimationPlayer>("ShellAnimationPlayer");
            SignalBus.Instance.UpgradeStatusChanged += OnUpgradeStatusChanged;
            SignalBus.Instance.Connect(
                SignalBus.SignalName.ShotgunStateUpdated,
                new Callable(this, nameof(OnShotgunStateUpdated)));
            // TODO: HACK OF THE MOST HACKIEST KIND. For shame.
            Visible = GameManager.Instance.SessionData.CurrentUpgrades[Config.UpgradeKey.ShootFront];
            //Visible = false;
        }

        public override void _ExitTree()
        {
            base._ExitTree();
            SignalBus.Instance.UpgradeStatusChanged -= OnUpgradeStatusChanged;
        }

        private void OnUpgradeStatusChanged(int upgradeKey, bool enabled)
        {
            Config.UpgradeKey key = (Config.UpgradeKey)upgradeKey;
            if (key == Config.UpgradeKey.ShootFront)
            {
                //GD.Print("Shotgun display visibility: " + enabled);
                Visible = enabled;
                Reset();
            }
        }
        

        private float ReloadToAnimationSpeedScale(float reloadTime)
        {
            return 1.0f / reloadTime;
        }

        private void OnShotgunStateUpdated(int chamberToUpdate, float reloadTime)
        {
            if (chamberToUpdate == 1)
            {
                // Chamber 1 was emptied. Reload not called.
                if (reloadTime < 0)
                {
                    _shellAnimationPlayer.Play(AnimationChamberOneEmptying);
                }
                // Chamber 1 reload called with reload time.
                else
                {
                    float speedScale = ReloadToAnimationSpeedScale(reloadTime);
                    _reloadAnimationPlayer.Play(AnimationChamberOneReload, customSpeed: speedScale);
                }
            }

            if (chamberToUpdate == 2)
            {
                // Chamber 2 spent state is called. This happens when chamber 1 is shot while chamber 2 is being loaded.
                // In this case chamber 1 will play empty animation
                if (reloadTime < -1)
                {
                    _reloadAnimationPlayer.Play(AnimationChamberTwoSpentState);
                    _reloadAnimationPlayer.Advance(0);
                }
                // Chamber 2 shot, reload not started.
                else if (reloadTime < 0)
                {
                    _shellAnimationPlayer.Play(AnimationChamberTwoEmptying);
                }
                // Chamber 2 reload starts.
                else if (reloadTime > 0)
                {
                    float speedScale = ReloadToAnimationSpeedScale(reloadTime);
                    _reloadAnimationPlayer.Play(AnimationChamberTwoReload, customSpeed: speedScale);
                }
            }
        }

        private void Reset()
        {
            _reloadAnimationPlayer.Stop();
            _shellAnimationPlayer.Play(AnimationReset);
            _shellAnimationPlayer.Advance(0);

        }
    }
}