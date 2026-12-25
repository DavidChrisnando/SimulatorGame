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

        /// <summary>Runs at every start of Play, before the first scene. A test run that was stopped halfway can't leave its folder behind.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void UseTheNormalPlace() => FolderForTests = null;

        private static string Folder => FolderForTests ?? Application.persistentDataPath;
        private static string MainPath => Path.Combine(Folder, "save.json");
        private static string BackupPath => Path.Combine(Folder, "save-backup.json");
        private static string UnreadablePath => Path.Combine(Folder, "save-unreadable.json");
        private static string TemporaryPath => Path.Combine(Folder, "save-new.json");

        public static void Write(SaveData save)
        {
            try
            {
                // The old save stays complete until the new one is, in case the phone switches off halfway.
                File.WriteAllText(TemporaryPath, JsonUtility.ToJson(save));
                if (File.Exists(MainPath))
                {
                    // Renaming is much quicker than copying, because after months of play the save is large.
                    File.Delete(BackupPath);
                    File.Move(MainPath, BackupPath);
                }
                File.Move(TemporaryPath, MainPath);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogError("The game could not be saved: " + error.Message);
            }
        }

        /// <summary>
        /// Returns the newest saved game that can be read, or null if there is none. If the phone switched off
        /// just before the last step of saving, the newest one still has its temporary name.
        /// </summary>
        public static SaveData Read() => ReadFrom(MainPath) ?? ReadFrom(TemporaryPath) ?? ReadFrom(BackupPath);

        private static SaveData ReadFrom(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var save = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                string problem = save == null ? "it is empty" : save.FindProblem();
                if (problem == null) return save;
                Debug.LogWarning($"This save can't be used, because {problem}: {path}");
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                Debug.LogWarning($"This save can't be read: {path}. {error.Message}");
            }
            KeepUnreadable(path);
            return null;
        }

        /// <summary>The game will write over this file, so a copy stays in case it can be repaired by hand.</summary>
        private static void KeepUnreadable(string path)
        {
            try
            {
                File.Copy(path, UnreadablePath, true);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogWarning("The unreadable save could not be copied: " + error.Message);
            }
        }
    }
}
