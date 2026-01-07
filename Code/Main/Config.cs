// (c) 2025 Else Hell Entertainment
// License: MIT License

using System;
using System.Collections.Generic;
using Godot;

namespace Hellmower
{
    public static partial class Config
    {
        public static class ErrorMessages
        {
            public static class UiManager
            {
                public const string InstanceNotFound = "Cannot find UiManager instance";
            }

            public const string SessionDataInstanceNotFound = "Cannot find SessionData instance";
        }

        public static class UiNodeNames
        {
            public const string Hud = "Hud";
            public const string MenuMain = "MenuMain";
            public const string MenuPause = "MenuPause";
            public const string MenuSettings = "MenuSettings";
            public const string MenuControls = "MenuControls";
            public const string MenuGameOver = "MenuGameOver";
        }

        /// <summary>
        /// Names of the input actions.
        /// </summary>
        public static class Input
        {
            public const string TogglePauseMenu = "pause";
        }

        /// <summary>
        /// Keys used for the upgrades dictionary.
        /// </summary>
        public enum UpgradeKey
        {
            None = 0,
            ShootFront,
            Jump,
            ShootUp,
            Melee,
        }

        public enum StageThemeMusic
        {
            None = 0,
            MainTheme,
            Interlude,
            Theme1,
            Theme2,
            Theme3,
            Theme4,
            Theme5,
            Theme6,
            Theme7,
            Theme8,
            Theme9,
        }

        /// <summary>
        /// Initial level settings. Used when loading the first level of the game or if loading the
        /// <see cref="SessionData"/> fails.
        /// </summary>
        public static class LevelSettings
        {
            /// <summary>
            /// The minimum number of lives the player can have.
            /// </summary>
            public const int MinimumLives = 0;

            /// <summary>
            /// The maximum number of lives the player can have.
            /// </summary>
            public const int MaximumLives = 15;

            /// <summary>
            /// The amount of health the player has when the game begins.
            /// </summary>
            public const int InitialLives = 5;

            /// <summary>
            /// The maximum number of kills before the counter is reset.
            /// </summary>
            public const int MaximumScore = 20;

            /// <summary>
            /// Upgrades that are available when the game begins.
            /// </summary>
            public static readonly Dictionary<UpgradeKey, bool> InitialUpgrades = new() // TODO: Change upgrade dict type to godot dict.
            {
                { UpgradeKey.ShootFront, false },
                { UpgradeKey.Jump, false },
                { UpgradeKey.ShootUp, false },
                { UpgradeKey.Melee, false },
            };

            public const string IntroScene = "IntroScene";
            public const string MainMenuBackgroundLevel = "LevelMenuBackground";
            public const string InitialLevelName = "IntroScene";

            public static readonly Dictionary<string, string> LevelProgressionDict = new()
            {
                { "IntroScene", "Level1" },
                { "Level1", "Level2" },
                { "Level2", "Level3" },
                { "Level3", "Level4" },
                { "Level4", "Level5" },
                { "Level5", "EndingScene"}
            };
        }

        public static class FilePathsAndDirectories
        {
            public static readonly StringName LevelDirectory = "res://Scenes/Levels/";
            public static readonly StringName SaveFilePath = "user://savefileV1.json";
            public static readonly StringName PlayerScenePath =
                "res://Scenes/Objects/Player/Player_v2.tscn";
            public static readonly StringName SettingsFilePath = "user://settings.json";
        }

        public static class AudioBus
        {
            public static readonly StringName Master = "Master";
            public static readonly StringName Music = "Music";
            public static readonly StringName Sfx = "Sfx";
        }

        public static class DebugMode
        {
            public const bool All = false;
            public static readonly bool SignalConnections = All || true;
        }
    }
}
