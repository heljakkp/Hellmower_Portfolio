using Godot;
using System;
using Hellmower;
using Hellmower.States.Ui;

namespace Hellmower.Ui
{
    public partial class MenuGameOver : Menu
    {
        [Export]
        private Button _btnRetry;

        [Export]
        private Button _btnOptions;

        [Export]
        private Button _btnMainMenu;

        [Export]
        private Button _btnQuit;

        public override void _Ready()
        {
            _btnRetry.Pressed += OnBtnRetryPressed;
            _btnOptions.Pressed += OnBtnOptionsPressed;
            _btnMainMenu.Pressed += OnBtnMainMenuPressed;
            _btnQuit.Pressed += OnBtnQuitPressed;
        }

        public override void _ExitTree()
        {
            _btnRetry.Pressed -= OnBtnRetryPressed;
            _btnOptions.Pressed -= OnBtnOptionsPressed;
            _btnMainMenu.Pressed -= OnBtnMainMenuPressed;
            _btnQuit.Pressed -= OnBtnQuitPressed;
        }

        private void OnBtnRetryPressed()
        {
            GameManager.Instance.RetryLevel();
        }

        private void OnBtnOptionsPressed()
        {
            GameManager.Instance.UiManager.TransitionTo(UiType.Options);
        }

        private void OnBtnMainMenuPressed()
        {
            GameManager.Instance.ReturnToMainMenu();
        }

        private void OnBtnQuitPressed()
        {
            GameManager.Instance.QuitGame();
        }
    }
}
