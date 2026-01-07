using System;
using Godot;
using Hellmower.States.Ui;

namespace Hellmower.Ui
{
    public partial class MenuPause : Menu
    {
        [Export]
        private Button _btnContinue;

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
            _btnContinue.Pressed += OnBtnContinuePressed;
            _btnRetry.Pressed += OnBtnRetryPressed;
            _btnOptions.Pressed += OnBtnOptionsPressed;
            _btnMainMenu.Pressed += OnBtnMainMenuPressed;
            _btnQuit.Pressed += OnBtnQuitPressed;
        }

        public override void _ExitTree()
        {
            _btnContinue.Pressed -= OnBtnContinuePressed;
            _btnRetry.Pressed -= OnBtnRetryPressed;
            _btnOptions.Pressed -= OnBtnOptionsPressed;
            _btnMainMenu.Pressed -= OnBtnMainMenuPressed;
            _btnQuit.Pressed -= OnBtnQuitPressed;
        }

        private void OnBtnContinuePressed()
        {
            GameManager.Instance.UnPause();
            GameManager.Instance.UiManager.TransitionToPrevious();
        }

        private void OnBtnRetryPressed()
        {
            GameManager.Instance.UnPause(); // TODO: Causes illegal transition Hud -> Hud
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
