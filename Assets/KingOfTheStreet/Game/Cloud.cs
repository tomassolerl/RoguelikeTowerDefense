using System;
using System.Text;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace KingOfTheStreet.Game
{
    /// <summary>Takes the questions of <see cref="CloudSync"/> to the server, whose address is in Resources/Data/server.json.</summary>
    public static class Cloud
    {
        [Serializable]
        private sealed class ServerFile
        {
            public string address;
        }

        private const int MaxSeconds = 15;

        private static string address;

        /// <summary>Null if the game has no server: then everything works as without a connection, and nothing speaks of players.</summary>
        public static CloudSync Open()
        {
            address = JsonUtility.FromJson<ServerFile>(Resources.Load<TextAsset>("Data/server").text).address;
            return string.IsNullOrEmpty(address)
                ? null
                : new CloudSync(name => Preferences.Get(name, ""), Write, Send, Guid.NewGuid().ToString("N"));
        }

        /// <summary>Sends it without waiting, for when the browser may be about to close the game.</summary>
        public static void SendLast(CloudMessage message) => Browser.SendLast(address + "/save", JsonUtility.ToJson(message));

        private static void Write(string name, string value)
        {
            Preferences.Set(name, value);
            Preferences.Save();
        }

        private static void Send(string path, CloudMessage question, Action<int, CloudMessage> answered)
        {
            var request = new UnityWebRequest(address + path, UnityWebRequest.kHttpVerbPOST)
            {
                // As plain text, or a browser would ask for permission before each one.
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(question))) { contentType = "text/plain;charset=UTF-8" },
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = MaxSeconds
            };
            request.SendWebRequest().completed += _ =>
            {
                int status = (int)request.responseCode;
                CloudMessage answer = null;
                try
                {
                    answer = JsonUtility.FromJson<CloudMessage>(request.downloadHandler.text);
                }
                catch (ArgumentException)
                {
                    // Not the server, but something in between, such as the page of a hotel that asks for a password.
                }
                request.Dispose();
                answered(answer == null ? 0 : status, answer ?? new CloudMessage());
            };
        }
    }
}
