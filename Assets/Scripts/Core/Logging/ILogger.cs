namespace BattleFramework.Core.Logging
{
    public interface ILogger
    {
        void Info(LogCategory category, string message);
        void Warn(LogCategory category, string message);
        void Error(LogCategory category, string message);
    }
}
