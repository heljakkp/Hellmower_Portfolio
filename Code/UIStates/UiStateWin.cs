namespace Hellmower.States.Ui
{
    public class UiStateWin : UiState
    {
        public override UiType UiType => UiType.Win;
        public override string ScenePath => "res://Scenes/UI/MenuWin.tscn";

        public UiStateWin()
        {
            AddTargetUi(UiType.MainMenu);
            AddTargetUi(UiType.Options);
        }
    }
}
