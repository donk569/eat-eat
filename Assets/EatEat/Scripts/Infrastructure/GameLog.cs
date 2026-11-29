using System;
using UnityEngine;

namespace EatEat.Infrastructure
{
    public static class GameLog
    {
        public static void Info(string area, string message) => Debug.Log($"[EatEat/{area}] {message}");
        public static void Warn(string area, string message) => Debug.LogWarning($"[EatEat/{area}] {message}");

        public static void Error(string area, Exception exception)
        {
            Debug.LogError($"[EatEat/{area}] {exception}");
        }
    }
}
