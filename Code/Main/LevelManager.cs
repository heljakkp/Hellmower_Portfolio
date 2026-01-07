using Godot;
using System;

namespace Hellmower
{
    public partial class LevelManager : Node2D
    {
        /// <summary>
        /// Unloads all children of the LevelManager and queues them to be
        /// freed.
        /// </summary>
        private void UnloadLevels()
        {
            GD.Print("LevelManager - Unloading existing levels...");
            foreach (var level in GetChildren())
            {
                RemoveChild(level);
                level.Name = $"REMOVED_{level.Name}";
                level.QueueFree();
            }
        }

        /// <summary>
        /// Loads a <see cref="Level"/> by the given name from the levels
        /// directory (see <see cref="Config.FilePathsAndDirectories.LevelDirectory"/>)
        /// and adds it as a child to <see cref="LevelManager"/>.
        /// </summary>
        ///
        /// <param name="levelName">The name of the level to load. Must be the
        ///     same as the filename without the extension.</param>
        ///
        /// <returns><c>true</c> if the level is loaded successfully,
        ///     <c>false</c> otherwise.</returns>
        public bool LoadLevel(string levelName)
        {
            GD.Print($"LevelManager - Loading level '{levelName}'...");

            UnloadLevels();

            // Prevent adding level if one is already loaded.
            if (GetChildCount() > 0)
            {
                GD.PrintErr("LevelManager - Failed to load level. A level is already loaded.");
                return false;
            }

            var levelPath = $"{Config.FilePathsAndDirectories.LevelDirectory}/{levelName}.tscn";
            var level = ResourceLoader.Load<PackedScene>(levelPath).Instantiate<Level>();

            if (level == null)
            {
                GD.PrintErr($"LevelManager - Failed to load level from '{levelPath}'.");
                return false;
            }

            level.Name = levelName;
            AddChild(level, forceReadableName: true);
            GD.Print($"LevelManager - Level '{Level.Current.Name}' loaded successfully.");
            return true;
        }

        /// <summary>
        /// Loads the next level if one is configured. The name of the next
        /// level is defined in <see cref="Config.LevelSettings.LevelProgressionDict"/>.
        /// </summary>
        ///
        /// <param name="currentLevelName">The name of the current level.</param>
        ///
        /// <returns><c>true</c> if the level is loaded successfully,
        ///     <c>false</c> otherwise.</returns>
        public bool LoadNextLevel(string currentLevelName)
        {
            var nextLevelName = GetNextLevelName(currentLevelName);

            if (nextLevelName == null)
            {
                GD.PrintErr($"LevelManager - No next level configured for level '{currentLevelName}'.");
                return false;
            }

            return LoadLevel(nextLevelName);
        }

        /// <summary>
        /// Returns the name of the next level if one is configured. If no next
        /// level is found in <see cref="Config.LevelSettings.LevelProgressionDict"/>,
        /// returns <c>null</c>.
        /// </summary>
        ///
        /// <param name="currentLevelName">The name of the current level.</param>
        ///
        /// <returns>Name of the next level if one is configured, <c>null</c>
        ///     otherwise.</returns>
        private string GetNextLevelName(string currentLevelName)
        {
            return Config.LevelSettings.LevelProgressionDict.ContainsKey(currentLevelName)
                ? Config.LevelSettings.LevelProgressionDict[currentLevelName]
                : null;
        }
    }
}
