using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>What only the web version can do or needs. Out of the browser, <see cref="IsWeb"/> is false and the rest does nothing.</summary>
    public static class Browser
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        public static readonly bool IsWeb = true;

        // The strings that they return are freed by Unity.
        [DllImport("__Internal")] private static extern string KingRead(string key);
        [DllImport("__Internal")] private static extern int KingWrite(string key, string value);
        [DllImport("__Internal")] private static extern string KingLanguages();
        [DllImport("__Internal")] private static extern int KingMayForget();
        [DllImport("__Internal")] private static extern void KingShowText(string title, string text, string action, string back, string note, string copied);
        [DllImport("__Internal")] private static extern void KingAskText(string title, string action, string back, Action<string> answered);
        [DllImport("__Internal")] private static extern int KingIsShowing();
        [DllImport("__Internal")] private static extern void KingSendLast(string address, string text);
#else
        public static readonly bool IsWeb = false;

        private static string KingRead(string key) => null;
        private static int KingWrite(string key, string value) => 0;
        private static string KingLanguages() => "";
        private static int KingMayForget() => 0;
        private static void KingShowText(string title, string text, string action, string back, string note, string copied) { }
        private static void KingAskText(string title, string action, string back, Action<string> answered) { }
        private static int KingIsShowing() => 0;
        private static void KingSendLast(string address, string text) { }
#endif

        // Never change it: what players have saved is under it. It does not depend on the address of the game, which itch.io
        // changes with each upload, unlike PlayerPrefs and persistentDataPath.
#if KING_TEST_BUILD
        // All the games of itch.io share what the browser keeps, so without its own folder this one would touch the real progress.
        private const string Folder = "king-of-the-street-test/";
#else
        private const string Folder = "king-of-the-street/";
#endif

        private static Action<string> onAnswer;
        private static bool wasShowing;

        /// <summary>Null if there is nothing.</summary>
        public static string Read(string name) => KingRead(Folder + name);

        /// <summary>Returns false if the browser does not let the page keep it.</summary>
        public static bool Write(string name, string value) => KingWrite(Folder + name, value) != 0;

        /// <summary>The codes of the languages that the browser asks for, such as "es-ES,en", with the best first.</summary>
        public static string Languages => KingLanguages();

        /// <summary>
        /// Whether it is a phone or a tablet of Apple with the game inside another page, as in itch.io. Its browsers accept what
        /// is saved, and may delete it when they close, so nothing in the game can find out.
        /// </summary>
        public static bool MayForget => KingMayForget() != 0;

        /// <summary>Whether a box of the page is over the game.</summary>
        public static bool IsShowing => KingIsShowing() != 0;

        /// <summary>Call it every frame. The game takes all the keys of the page, except while the player writes in one of its boxes.</summary>
        public static void Refresh()
        {
            bool isShowing = IsShowing;
            if (isShowing == wasShowing)
                return;
            wasShowing = isShowing;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = !isShowing;
#endif
        }

        /// <summary>Shows a text with a button that copies it.</summary>
        /// <param name="note">What a phone offers to send to another app, such as its notes, instead of copying the text. Empty for only copying.</param>
        /// <param name="copied">What the box says once it has copied the text. Empty for nothing more than a mark.</param>
        public static void ShowText(string title, string text, string action, string back, string note = "", string copied = "") =>
            KingShowText(title, text, action, back, note, copied);

        /// <summary>Sends a text to a server even if the page closes right after. Nobody knows whether it arrives.</summary>
        public static void SendLast(string address, string text) => KingSendLast(address, text);

        /// <summary>Asks for a text, which the player pastes or writes.</summary>
        public static void AskText(string title, string action, string back, Action<string> answered)
        {
            onAnswer = answered;
            KingAskText(title, action, back, Answered);
        }

        [AOT.MonoPInvokeCallback(typeof(Action<string>))]
        private static void Answered(string text) => onAnswer?.Invoke(text);
    }

    /// <summary>The settings of the player: as PlayerPrefs, but they last in the browser too.</summary>
    public static class Preferences
    {
        // Some are read in every frame, and asking the browser is slow. It also makes them last until the game closes if it keeps nothing.
        private static readonly Dictionary<string, string> Known = new Dictionary<string, string>();

        /// <summary>What the game keeps while it tests another server is apart.</summary>
        private static readonly string Start = Cloud.TestServer == null ? "" : "test.";

        public static string Get(string key, string fallback) =>
            Browser.IsWeb ? Read(key) ?? fallback : PlayerPrefs.GetString(Start + key, fallback);

        public static int Get(string key, int fallback) =>
            Browser.IsWeb ? int.TryParse(Read(key), out int value) ? value : fallback : PlayerPrefs.GetInt(Start + key, fallback);

        public static void Set(string key, string value)
        {
            if (Browser.IsWeb)
                Write(key, value);
            else
                PlayerPrefs.SetString(Start + key, value);
        }

        public static void Set(string key, int value)
        {
            if (Browser.IsWeb)
                Write(key, value.ToString(CultureInfo.InvariantCulture));
            else
                PlayerPrefs.SetInt(Start + key, value);
        }

        private static string Read(string key)
        {
            if (!Known.TryGetValue(key, out string value))
                Known[key] = value = Browser.Read(key);
            return value;
        }

        private static void Write(string key, string value)
        {
            Known[key] = value;
            Browser.Write(key, value);
        }

        public static void Save()
        {
            if (!Browser.IsWeb)
                PlayerPrefs.Save();
        }
    }
}
