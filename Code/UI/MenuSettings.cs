using System;
using Godot;
using Hellmower.Data;

namespace Hellmower.Ui
{
    public partial class MenuSettings : Menu
    {
        [Export]
        private AudioTab _audioTab;

        [Export]
        private VideoTab _videoTab;

        [Export]
        private Button _btnBack;

        public override void _Ready()
        {
            _audioTab.Initialize();
            _videoTab.Initialize(
                GameManager.Instance.SettingsManager.CurrentSettingsData.VideoSettingsData
            ); // TODO: Is this the right place for this?
        }

        public override void _EnterTree()
        {
            _btnBack.Pressed += OnBtnBackPressed;
        }

        public override void _ExitTree()
        {
            _btnBack.Pressed -= OnBtnBackPressed;
        }

        private void OnBtnBackPressed()
        {
            GameManager.Instance.SettingsManager.SaveSettings(); // TODO: Is this the right place for this?
            GameManager.Instance.SettingsManager.SaveSettingsToFile(
                Config.FilePathsAndDirectories.SettingsFilePath
            );
            GameManager.Instance.UiManager.TransitionToPrevious();
        }
    }
}
