namespace Hellmower.States.Ui
{
    public class UiStateGameOver : UiState
    {
        public override UiType UiType => UiType.GameOver;
        public override string ScenePath => "res://Scenes/UI/MenuGameOver.tscn";

        public UiStateGameOver()
        {
            AddTargetUi(UiType.MainMenu);
            AddTargetUi(UiType.Hud);
            AddTargetUi(UiType.Options);
        }
    }
}
