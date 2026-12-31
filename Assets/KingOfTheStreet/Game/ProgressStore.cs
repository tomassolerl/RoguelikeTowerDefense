using System;
using System.IO;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Keeps the progress of the player in a file of their computer. It never overwrites one that it cannot read.</summary>
    public sealed class ProgressStore
    {
        private const string FileName = "progress";

        private readonly string path = Path.Combine(Application.persistentDataPath, FileName + ".json");
        private bool canSave = true;

        private string Backup => path + ".bak";

        public Progress Load(GameData data)
        {
            try
            {
                OldSave.Bring(Application.persistentDataPath, Path.GetFileName(path), Path.GetFileName(Backup));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // Saving now would hide the old progress for good. The next start tries again.
                Debug.LogError("Could not bring the old progress, so nothing will be saved: " + e);
                canSave = false;
            }

            // The backup is what was saved the time before.
            foreach (string file in new[] { path, Backup })
            {
                try
                {
                    if (File.Exists(file))
                        return Progress.FromFile(JsonUtility.FromJson<ProgressFile>(File.ReadAllText(file)), data);
                }
                catch (Exception e) when (e is FormatException || e is ArgumentException)
                {
                    Debug.LogError("Broken progress file, kept as .broken: " + file + "\n" + e);
                    KeepBroken(file);
                }
                catch (Exception e)
                {
                    // It comes from a later version, or the system does not let it be read: better not to touch it.
                    Debug.LogError("Progress will not be saved: " + e);
                    canSave = false;
                    return new Progress();
                }
            }
            return new Progress();
        }

        public void Save(Progress progress)
        {
            if (!canSave)
                return;
            try
            {
                // Written apart and then swapped, so that a power cut cannot leave half a file.
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(progress.ToFile()));
                if (File.Exists(path))
                    File.Replace(temporary, path, Backup);
                else
                    File.Move(temporary, path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError("Could not save the progress: " + e);
            }
        }

        private void KeepBroken(string file)
        {
            try
            {
                File.Copy(file, file + ".broken", true);
                File.Delete(file);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                canSave = false;
            }
        }
    }
}
