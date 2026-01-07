namespace Hellmower.States.Ui
{
    public class UiStateOptionsMenu : UiState
    {
        public override UiType UiType => UiType.Options;
        public override string ScenePath => "res://Scenes/UI/MenuSettings.tscn";
        public override bool IsAdditive => true;

        public UiStateOptionsMenu()
        {
            AddTargetUi(UiType.MainMenu);
            AddTargetUi(UiType.Pause);
            AddTargetUi(UiType.GameOver);
            AddTargetUi(UiType.Win);
        }
    }
}
