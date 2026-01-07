using Godot;

namespace Hellmower
{
    public static partial class Config
    {
        public static class VideoSettingsData
        {
            public static readonly StringName SettingsFileSectionName = "Video";
            public static readonly StringName KeyResolutionMultiplier = "ResolutionMultiplier";
            public static readonly StringName KeyIsFullscreen = "IsFullscreen";

            public static readonly Vector2I BaseResolution = new(640, 360);
            public const int DefaultResolutionMultiplier = 1;
            public const bool DefaultIsFullscreen = false;
        }
    }
}
