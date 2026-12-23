using Serilog;

namespace Petronas.Core.Helpers
{
    public static class LoggerHelper
    {
        public static bool IsWriteLog { get; set; }
        public static string LogPath { get; set; }

        public static void Init()
        {
            var systemPath = System.Web.Hosting.HostingEnvironment.MapPath("~/WebLogs/web_log_.log");

            if (!string.IsNullOrEmpty(LogPath) && LogPath.Contains("web_log"))
            {
                LogPath = System.Web.Hosting.HostingEnvironment.MapPath(LogPath);
            }

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.File(!string.IsNullOrEmpty(LogPath) ? LogPath : systemPath,
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
            Log.Information("Start Logger...");
        }


        public static void WriteLog(string logMessage)
        {
            if (IsWriteLog)
            {
                Log.Information($"myHSSE UAUC Application: {logMessage}");
            }
        }

        public static void WriteError(string logMessage)
        {
            if (IsWriteLog)
            {
                Log.Error($"myHSSE UAUC Application: {logMessage}");
            }
        }

        public static void WriteLog(string message, System.Exception ex)
        {
            WriteLog($"{message} Reason: {ex.Message} {ex.StackTrace}");
        }

        public static void WriteError(System.Exception ex)
        {
            WriteLog($"{ex}");
        }

        public static void WriteLogRecipientFail(string message, string ex)
        {
            WriteLog($"Reason: {message} {ex}");
        }
    }
}
