using System.IO;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Unity names the folder of the save after the author and the game. Both changed in 1.0,
    /// so what was saved before is copied from the old folder. The old files are never touched.
    /// </summary>
    public static class OldSave
    {
        private const string Author = "DefaultCompany";
        private const string Game = "KingOfTheStreet";

        /// <param name="folder">Where the game saves now, in the shape author/game.</param>
        /// <param name="files">The save first, and then its backup.</param>
        /// <returns>Whether anything was copied.</returns>
        public static bool Bring(string folder, params string[] files)
        {
            string shared = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(folder)));
            if (shared == null)
                return false;
            foreach (string file in files)
                if (File.Exists(Path.Combine(folder, file)))
                    return false;

            bool copied = false;
            foreach (string file in files)
            {
                string old = Path.Combine(shared, Author, Game, file);
                if (!File.Exists(old))
                    continue;
                Directory.CreateDirectory(folder);
                // Copied apart and then renamed, so that a power cut cannot leave half a file.
                string target = Path.Combine(folder, file);
                File.Copy(old, target + ".tmp", true);
                File.Move(target + ".tmp", target);
                copied = true;
            }
            return copied;
        }
    }
}
