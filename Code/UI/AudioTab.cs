// Modified from original implementation by Sami Kojo under 3-Clause BSD License.
// Source: https://github.com/samikojo-tuni/GArkanoid-2025/blob/8ce89d9e5dea3cdaa829bfdf62549168046435db/Code/UI/UIOptions.cs
// License: https://github.com/samikojo-tuni/GArkanoid-2025/blob/8ce89d9e5dea3cdaa829bfdf62549168046435db/LICENSE

using Godot;
using System;

namespace Hellmower.Ui
{
    public partial class AudioTab : Control
    {
        [Export]
        private VolumeSlider _masterVolumeSlider;

        [Export]
        private VolumeSlider _musicVolumeSlider;

        [Export]
        private VolumeSlider _sfxVolumeSlider;

        [Export]
        private string _masterDisplayName;

        [Export]
        private string _musicDisplayName;

        [Export]
        private string _sfxDisplayName;

        public void Initialize()
        {
            SetupVolumeSlider(_masterVolumeSlider, Config.AudioBus.Master, _masterDisplayName);
            SetupVolumeSlider(_musicVolumeSlider, Config.AudioBus.Music, _musicDisplayName);
            SetupVolumeSlider(_sfxVolumeSlider, Config.AudioBus.Sfx, _sfxDisplayName);
        }

        public override void _EnterTree()
        {
            _masterVolumeSlider.VolumeChanged += OnVolumeChanged;
            _musicVolumeSlider.VolumeChanged += OnVolumeChanged;
            _sfxVolumeSlider.VolumeChanged += OnVolumeChanged;
        }

        public override void _ExitTree()
        {
            _masterVolumeSlider.VolumeChanged -= OnVolumeChanged;
            _musicVolumeSlider.VolumeChanged -= OnVolumeChanged;
            _sfxVolumeSlider.VolumeChanged -= OnVolumeChanged;
        }

        private bool SetupVolumeSlider(VolumeSlider volumeSlider, string busName, string displayName)
        {
            var busIndex = AudioServer.GetBusIndex(busName);
            var validBus = busIndex >= 0;

            if (validBus)
            {
                var volumeDb = AudioServer.GetBusVolumeDb(busIndex);
                volumeSlider.Setup(busName, displayName, volumeDb);
            }
            else
            {
                GD.PrintErr($"Failed to initialize volume slider, invalid bus name '{busName}'");
            }

            return validBus;
        }

        private void OnVolumeChanged(string busName, float volumeDb)
        {
            var busIndex = AudioServer.GetBusIndex(busName);
            if (busIndex >= 0)
            {
                AudioServer.SetBusVolumeDb(busIndex, volumeDb);
            }
        }
    }
}
