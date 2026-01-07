using System.Collections.Generic;
using Godot;

namespace Hellmower
{
    public partial class SaveManager : Node
    {
        public bool SaveSessionData(SessionData sessionData)
        {
            GD.Print("SaveManager - Attempting to save session data...");

            Godot.Collections.Dictionary<string, Variant> saveData = new();
            saveData.Add("CurrentLevel", sessionData.CurrentLevel);
            saveData.Add("CurrentLives", sessionData.CurrentLives);
            saveData.Add("CurrentScore", sessionData.CurrentScore);
            //saveData.Add("CurrentUpgrades", sessionData.CurrentUpgrades);
            saveData.Add("CurrentLevelCleared",  sessionData.CurrentLevelCleared);

            var jsonString = Json.Stringify(saveData);

            var file = FileAccess.Open(Config.FilePathsAndDirectories.SaveFilePath, FileAccess.ModeFlags.Write);
            file.StoreString(jsonString);
            file.Close();
            file.Dispose();

            GD.Print("SaveManager - Successfully saved session data.");
            return true;
        }

        public SessionData LoadSessionData()
        {
            GD.Print("SaveManager - Attempting to load session data...");

            var file = FileAccess.Open(Config.FilePathsAndDirectories.SaveFilePath, FileAccess.ModeFlags.Read);
            var jsonString = file.GetAsText();
            file.Close();
            file.Dispose();

            var jsonLoader = new Json();
            var loadError = jsonLoader.Parse(jsonString);

            if (loadError != Error.Ok)
            {
                GD.PrintErr($"SaveManager - Failed to load session data, {loadError}.");
                return null;
            }

            var saveData = (Godot.Collections.Dictionary)jsonLoader.Data;
            var sessionData = new SessionData();
            // TODO: Find a way to store level file name for load/save purposes.
            // sessionData.CurrentLevel = (string)saveData["CurrentLevel"];
            sessionData.CurrentLives = (int)saveData["CurrentLives"];
            sessionData.CurrentScore = (int)saveData["CurrentScore"];
            //sessionData.CurrentUpgrades = (Dictionary<Config.UpgradeKey, bool>)saveData["CurrentUpgrades"];
            sessionData.CurrentLevelCleared = (bool)saveData["CurrentLevelCleared"];

            // Replace with actual loading logic.
            // SessionDataV2 sessionData = new SessionDataV2();
            // sessionData.CurrentLives = 2;
            // sessionData.CurrentLevel = "Level2";
            // sessionData.CurrentLevelCleared = true;
            // sessionData.CurrentScore = 123;
            // sessionData.CurrentUpgrades = new Dictionary<Config.UpgradeKey, bool>()
            // {
            //     { Config.UpgradeKey.ShootFront, true },
            //     { Config.UpgradeKey.Jump, false },
            //     { Config.UpgradeKey.ShootUp, false },
            //     { Config.UpgradeKey.Melee, false }
            // };

            GD.Print("SaveManager - Successfully loaded session data.");
            return sessionData;
        }
    }
}
