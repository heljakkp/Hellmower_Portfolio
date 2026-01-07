using System;
using Godot;

namespace Hellmower.Ui
{
    public partial class DisplayModeSelector : OptionButton
    {
        private const long ModeWindowed = 0;
        private const long ModeBorderless = 1;
        private const long ModeFullscreen = 2;

        public override void _Ready()
        {
            ItemSelected += OnItemSelected;
        }

        public override void _ExitTree()
        {
            ItemSelected -= OnItemSelected;
        }

        private void OnItemSelected(long itemIndex)
        {
            // TODO: Move the functionality to settings manager!

            var window = GetViewport().GetWindow();

            switch (itemIndex)
            {
                case ModeWindowed:
                    window.Mode = Window.ModeEnum.Windowed;
                    break;
                case ModeBorderless:
                    window.Mode = Window.ModeEnum.ExclusiveFullscreen;
                    break;
                case ModeFullscreen:
                    window.Mode = Window.ModeEnum.Fullscreen;
                    break;
                default:
                    GD.PrintErr($"Unknown display mode: '{itemIndex}'");
                    break;
            }
        }
    }
}
