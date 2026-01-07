namespace Hellmower.States.Ui
{
    public class UiStatePauseMenu : UiState
    {
        public override UiType UiType => UiType.Pause;
        public override string ScenePath => "res://Scenes/UI/MenuPause.tscn";
        public override bool IsAdditive => true;

        public UiStatePauseMenu()
        {
            AddTargetUi(UiType.MainMenu);
            AddTargetUi(UiType.Hud);
            AddTargetUi(UiType.Options);
        }
    }
}
