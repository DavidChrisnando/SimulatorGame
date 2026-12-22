using System;
using System.IO;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Keeps one saved game on the device, plus the save before it as a backup.</summary>
    public static class SaveFile
    {
        /// <summary>Tests use their own folder, so they never touch a real saved game. Null means the normal place.</summary>
        public static string FolderForTests { get; set; }

        private static string Folder => FolderForTests ?? Application.persistentDataPath;
        private static string MainPath => Path.Combine(Folder, "save.json");
        private static string BackupPath => Path.Combine(Folder, "save-backup.json");
        private static string TemporaryPath => Path.Combine(Folder, "save-new.json");

        public static void Write(SaveData save)
        {
            try
            {
                // The old save stays complete until the new one is, in case the phone switches off halfway.
                File.WriteAllText(TemporaryPath, JsonUtility.ToJson(save, true));
                if (File.Exists(MainPath))
                {
                    File.Copy(MainPath, BackupPath, true);
                    File.Delete(MainPath);
                }
                File.Move(TemporaryPath, MainPath);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogError("The game could not be saved: " + error.Message);
            }
        }

        /// <summary>Returns the saved game, or null if there is none that can be read.</summary>
        public static SaveData Read() => ReadFrom(MainPath) ?? ReadFrom(BackupPath);

        private static SaveData ReadFrom(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var save = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (save != null && save.version == SaveData.CurrentVersion) return save;
                Debug.LogWarning("This save has a version the game doesn't know: " + path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                Debug.LogWarning($"This save can't be read: {path}. {error.Message}");
            }
            return null;
        }
    }
}
