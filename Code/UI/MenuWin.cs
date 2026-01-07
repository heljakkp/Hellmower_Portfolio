using Godot;

namespace Hellmower.Ui
{
    public partial class MenuWin : Menu
    {
        [Export]
        private Button _btnMainMenu;

        [Export]
        private Button _btnQuit;

        public override void _EnterTree()
        {
            _btnMainMenu.Pressed += OnBtnMainMenuPressed;
            _btnQuit.Pressed += OnBtnQuitPressed;
        }

        public override void _ExitTree()
        {
            _btnMainMenu.Pressed -= OnBtnMainMenuPressed;
            _btnQuit.Pressed -= OnBtnQuitPressed;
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
