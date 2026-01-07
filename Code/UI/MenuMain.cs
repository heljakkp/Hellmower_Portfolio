using Godot;
using Hellmower.States.Ui;

namespace Hellmower.Ui
{
    public partial class MenuMain : Menu
    {
        [Export]
        private BaseButton _btnNewGame;

        [Export]
        private BaseButton _btnLoadGame;

        [Export]
        private BaseButton _btnSettings;

        [Export]
        private BaseButton _btnQuitGame;

        public override void _EnterTree()
        {
            _btnNewGame.Pressed += OnBtnNewGamePressed;
            _btnLoadGame.Pressed += OnBtnLoadGamePressed;
            _btnSettings.Pressed += OnBtnSettingsPressed;
            _btnQuitGame.Pressed += OnBtnQuitGamePressed;
        }

        public override void _ExitTree()
        {
            _btnNewGame.Pressed -= OnBtnNewGamePressed;
            _btnLoadGame.Pressed -= OnBtnLoadGamePressed;
            _btnSettings.Pressed -= OnBtnSettingsPressed;
            _btnQuitGame.Pressed -= OnBtnQuitGamePressed;
        }

        private void OnBtnNewGamePressed()
        {
            GameManager.Instance.StartNewGame();
        }

        private void OnBtnLoadGamePressed()
        {
            GameManager.Instance.LoadSavedGame();
        }

        private void OnBtnSettingsPressed()
        {
            GameManager.Instance.UiManager.TransitionTo(UiType.Options);
        }

        private void OnBtnQuitGamePressed()
        {
            GameManager.Instance.QuitGame();
        }
    }
}
