using NLog;
using NLog.Config;
using NLog.Targets;
using System.Text;

namespace TestPortal.Framework.Utils
{
    public static class LogCaptureHelper
    {
        private static MemoryTarget memoryTarget;
        private static LoggingConfiguration originalConfig;
        private const string MemoryTargetName = "MemoryTargetForTest";

        public static void StartCapture()
        {
            originalConfig = LogManager.Configuration;
            var newConfig = new LoggingConfiguration();

            foreach (var target in originalConfig.AllTargets)
            {
                newConfig.AddTarget(target);
            }

            foreach (var rule in originalConfig.LoggingRules)
            {
                newConfig.LoggingRules.Add(rule);
            }

            memoryTarget = new MemoryTarget
            {
                Name = MemoryTargetName,
                Layout = Configuration.ProjectConfig.Memory.Layout,
                MaxLogsCount = Configuration.ProjectConfig.Memory.MaxLogsCount,
            };
            newConfig.AddTarget(memoryTarget);
            newConfig.AddRule(LogLevel.Info, LogLevel.Fatal, memoryTarget);

            LogManager.Configuration = newConfig;
        }

        public static string StopAndGetLogs()
        {
            if (memoryTarget == null)
            {
                return string.Empty;
            }

            var logs = memoryTarget.Logs;
            var sb = new StringBuilder();

            foreach (var log in logs)
            {
                sb.AppendLine(log);
            }

            memoryTarget.Logs.Clear();
            LogManager.Configuration = originalConfig;
            memoryTarget = null;
            return sb.ToString();
        }
    }
}
