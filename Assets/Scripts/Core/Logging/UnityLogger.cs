using UnityEngine;

namespace BattleFramework.Core.Logging
{
    public sealed class UnityLogger : ILogger
    {
        public void Info(LogCategory category, string message)
        {
            Debug.Log(Format(category, message));
        }

        public void Warn(LogCategory category, string message)
        {
            Debug.LogWarning(Format(category, message));
        }

        public void Error(LogCategory category, string message)
        {
            Debug.LogError(Format(category, message));
        }

        private static string Format(LogCategory category, string message)
        {
            return $"[BattleFramework][{category}] {message}";
        }
    }
}
