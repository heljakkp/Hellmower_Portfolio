namespace Hellmower.States.Ui
{
    public class UiStateMainMenu : UiState
    {
        public override UiType UiType => UiType.MainMenu;
        public override string ScenePath => "res://Scenes/UI/MenuMain.tscn";

        public UiStateMainMenu()
        {
            AddTargetUi(UiType.Hud);
            AddTargetUi(UiType.Options);
        }

        public override void Enter(bool forceLoad = false)
        {
            base.Enter(forceLoad);
            GameManager.Instance.UnPause();
        }
    }
}
