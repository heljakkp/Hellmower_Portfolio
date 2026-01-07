using Godot;

namespace Hellmower
{
    public static partial class Config
    {
        public static class AudioSettingsData
        {
            public static readonly StringName SettingsFileSectionName = "Audio";

            public static readonly StringName MasterBusName = "Master";
            public static readonly StringName MusicBusName = "Music";
            public static readonly StringName SfxBusName = "Sfx";

            public const float DefaultMasterVolume = 1.0f;
            public const float DefaultMusicVolume = 1.0f;
            public const float DefaultSfxVolume = 1.0f;
        }
    }
}
