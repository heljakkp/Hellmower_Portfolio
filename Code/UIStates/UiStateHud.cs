namespace Hellmower.States.Ui
{
    public class UiStateHud : UiState
    {
        public override UiType UiType => UiType.Hud;
        public override string ScenePath => "res://Scenes/UI/Hud/HudNew.tscn";

        public UiStateHud()
        {
            AddTargetUi(UiType.Pause);
            AddTargetUi(UiType.GameOver);
            AddTargetUi(UiType.Win);
            AddTargetUi(UiType.MainMenu);
        }
    }
}
