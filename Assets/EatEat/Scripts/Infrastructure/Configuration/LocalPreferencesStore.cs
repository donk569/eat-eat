using System;
using System.IO;
using EatEat.Application.Networking;
using UnityEngine;

namespace EatEat.Infrastructure.Configuration
{
    public sealed class LocalPreferencesStore
    {
        private const int CurrentVersion = 1;
        private readonly string path;

        [Serializable]
        private sealed class Preferences
        {
            public int version;
            public string endpoint;
        }

        public LocalPreferencesStore(string path)
        {
            this.path = path ?? throw new ArgumentNullException(nameof(path));
        }

        public DirectEndpoint Load(DirectEndpoint fallback)
        {
            try
            {
                if (!File.Exists(path))
                    return fallback;

                var preferences = JsonUtility.FromJson<Preferences>(File.ReadAllText(path));
                if (preferences != null && preferences.version == CurrentVersion &&
                    DirectEndpoint.TryParse(preferences.endpoint, out var endpoint))
                    return endpoint;

                GameLog.Warn("Config", "Invalid or unsupported local preferences. Using defaults.");
            }
            catch (Exception exception) when (IsStorageError(exception))
            {
                GameLog.Warn("Config", $"Could not read local preferences ({exception.GetType().Name}).");
            }

            return fallback;
        }

        public void Save(DirectEndpoint endpoint)
        {
            var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                var preferences = new Preferences { version = CurrentVersion, endpoint = endpoint.ToString() };
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(preferences, true));
                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);
            }
            catch (Exception exception) when (IsStorageError(exception))
            {
                GameLog.Warn("Config", $"Could not save local preferences ({exception.GetType().Name}).");
            }
            finally
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (Exception exception) when (IsStorageError(exception))
                {
                    GameLog.Warn("Config", $"Could not clean up the temporary preferences file ({exception.GetType().Name}).");
                }
            }
        }

        private static bool IsStorageError(Exception exception)
        {
            return exception is IOException || exception is UnauthorizedAccessException ||
                   exception is ArgumentException || exception is NotSupportedException;
        }
    }
}
