using System;
using System.IO;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Keeps the progress of the player in a file of their computer, or in what the browser keeps for the web version. It never
    /// overwrites one that it cannot read.
    /// </summary>
    public sealed class ProgressStore
    {
        private static readonly string FileName = Cloud.TestServer == null ? "progress" : "progress-test";

        private readonly string path = DefaultPath;
        private bool canSave = true;

        private static string DefaultPath => Browser.IsWeb ? FileName : Path.Combine(Application.persistentDataPath, FileName + ".json");

        private string Backup => path + ".bak";

        /// <summary>Whether somebody has already played on this device.</summary>
        public static bool Exists => Browser.IsWeb ? ReadInBrowser(DefaultPath) != null : File.Exists(DefaultPath);

        public Progress Load(GameData data)
        {
            try
            {
                if (!Browser.IsWeb && Cloud.TestServer == null)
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
                    string text = Read(file);
                    if (text != null)
                        return Progress.FromFile(JsonUtility.FromJson<ProgressFile>(text), data);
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
            string text = TextOf(progress);
            if (Browser.IsWeb)
            {
                SaveInBrowser(text);
                return;
            }
            try
            {
                // Written apart and then swapped, so that a power cut cannot leave half a file.
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, text);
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

        /// <summary>Whether what it has loaded is what the player had. Otherwise it saves nothing, and the server must not get it either.</summary>
        public bool CanSave => canSave;

        /// <summary>What it saves, which is also what the server keeps.</summary>
        public static string TextOf(Progress progress) => JsonUtility.ToJson(progress.ToFile());

        /// <summary>Reads what <see cref="TextOf"/> gave, here or on another device.</summary>
        /// <param name="isLater">Whether it is good, but this version of the game is too old for it.</param>
        public static bool TryReadText(string text, GameData data, out Progress progress, out bool isLater)
        {
            progress = null;
            isLater = false;
            try
            {
                return TryConvert(JsonUtility.FromJson<ProgressFile>(text), data, out progress, out isLater);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>The progress as a text that the player can take away.</summary>
        public static string CodeOf(Progress progress)
        {
            ProgressFile file = progress.ToFile();
            return SaveCode.WriteShort(file) ?? SaveCode.Write(JsonUtility.ToJson(file));
        }

        /// <summary>Reads what <see cref="CodeOf"/> gave, here or on another device.</summary>
        /// <param name="isLater">Whether it is good, but this version of the game is too old for it.</param>
        public static bool TryRead(string code, GameData data, out Progress progress, out bool isLater)
        {
            progress = null;
            if (!SaveCode.TryReadShort(code, out ProgressFile file, out isLater))
            {
                if (isLater || !SaveCode.TryRead(code, out string text))
                    return false;
                try
                {
                    file = JsonUtility.FromJson<ProgressFile>(text);
                }
                catch (ArgumentException)
                {
                    return false;
                }
            }
            return TryConvert(file, data, out progress, out isLater);
        }

        private static bool TryConvert(ProgressFile file, GameData data, out Progress progress, out bool isLater)
        {
            progress = null;
            isLater = false;
            try
            {
                progress = Progress.FromFile(file, data);
                return true;
            }
            catch (NotSupportedException)
            {
                isLater = true;
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("The progress is broken: " + e);
                return false;
            }
        }

        /// <summary>Saves another progress over the one that there is, which stays as the backup. From then on it saves nothing: the game has to start again.</summary>
        public void Replace(Progress progress)
        {
            Save(progress);
            canSave = false;
        }

        /// <summary>Null if there is none.</summary>
        private static string Read(string file) =>
            Browser.IsWeb ? ReadInBrowser(file) : File.Exists(file) ? File.ReadAllText(file) : null;

        private static string ReadInBrowser(string file)
        {
            string text = Browser.Read(file);
            return string.IsNullOrEmpty(text) ? null : text;
        }

        // The browser writes each one whole or not at all. The backup is only for what a mistake of the game could save.
        private void SaveInBrowser(string text)
        {
            string before = ReadInBrowser(path);
            if (before == text)
                return;
            if (before != null)
                Browser.Write(Backup, before);
            if (!Browser.Write(path, text))
                Debug.LogWarning("The browser does not let the game save the progress.");
        }

        private void KeepBroken(string file)
        {
            if (Browser.IsWeb)
            {
                Browser.Write(file + ".broken", Browser.Read(file) ?? "");
                // Otherwise the next save would put it over the good backup.
                Browser.Write(file, "");
                return;
            }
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
