namespace CoreLogger
{
    public interface ICustomLoggerFactory
    {
        ILogger CreateLogger(string categoryName, string customMessageFormat = "", string customLogFilePathFormat = "");

        ILogger CreateServiceLogger(
            string categoryName,
            string customMessageFormat = "",
            string customLogFilePathFormat = "");

        public static readonly string Field_RequestId = "RequestId";
        public static readonly string Field_SystemId = "SystemId";
        public static readonly string Field_ActorId = "ActorId";

        public static string GetLogFilePathFormat(string categoryName)
        {
            // Get the directory where the application DLL is located
            var assemblyLocation = Assembly.GetEntryAssembly()?.Location;
            var baseDirectory = !string.IsNullOrEmpty(assemblyLocation)
                ? Path.GetDirectoryName(assemblyLocation)
                : AppDomain.CurrentDomain.BaseDirectory;

            // Create logs subfolder path
            var logsFolder = Path.Combine(baseDirectory!, "logs");

            // Ensure logs directory exists
            if (!Directory.Exists(logsFolder))
            {
                Directory.CreateDirectory(logsFolder);
            }

            // Return log file path with category name
            return Path.Combine(logsFolder, $"{categoryName}-.log");
        }

        public static string GetLogFormat(string category)
        {
            return "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] " +
                new Regex(@"\W+").Replace(category, string.Empty) +
                " {Level:u5} {SystemId} {ActorId} {RequestId} {Message:j}{EscapedException}{NewLine}{Exception}";
        }

        public static Dictionary<string, object> GenerateLoggerState()
        {
            var tempId = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            return new Dictionary<string, object>
            { { Field_RequestId, tempId }, { Field_SystemId, 0 }, { Field_ActorId, 0 }, };
        }

        public static LoggerConfiguration CreateLoggerConfiguration(
            string logCategory,
            string customMessageFormat = "",
            string customLogFilePathFormat = "",
            int retainedFileCountLimit = 31,
            long fileSizeLimitBytes = 1073741824L,
            SerilogConfig serilogConfig = null)
        {
            var config = serilogConfig ?? new SerilogConfig();

            // Resolve file path: parameter > config > default
            string filePath;
            if (!string.IsNullOrEmpty(customLogFilePathFormat))
            {
                filePath = customLogFilePathFormat;
            }
            else if (!string.IsNullOrEmpty(config.LogFilePath))
            {
                filePath = config.LogFilePath.Replace("{ServiceName}", logCategory);

                // Ensure directory exists
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
            else
            {
                filePath = GetLogFilePathFormat(logCategory);
            }

            // Resolve file template: parameter > config > default
            var fileTemplate = !string.IsNullOrEmpty(customMessageFormat)
                ? customMessageFormat
                : !string.IsNullOrEmpty(config.LogFileTemplate) ? config.LogFileTemplate : GetLogFormat(logCategory);

            // Resolve retained file count: parameter override > config
            var retainedCount = serilogConfig != null ? config.RetainedFileCountLimit : retainedFileCountLimit;

            // Resolve file size limit: parameter override > config
            var sizeLimit = serilogConfig != null ? config.FileSizeLimitBytes : fileSizeLimitBytes;

            // Resolve rolling interval
            var rollingInterval = ParseRollingInterval(config.RollingInterval);

            // Build minimum level
            var minimumLevel = ParseLogEventLevel(config.MinimumLevel, LogEventLevel.Debug);

            var loggerConfig = new LoggerConfiguration()
                .MinimumLevel
                .Is(minimumLevel)
                .Enrich
                .With(new ExceptionEnricher())
                .Enrich
                .FromLogContext();

            // Apply minimum level overrides
            var overrides = config.MinimumLevelOverride.Count > 0
                ? config.MinimumLevelOverride
                : new Dictionary<string, string>
                {
                { "System", "Information" },
                { "Microsoft", "Information" },
                { "Microsoft.EntityFrameworkCore", "Warning" }
                };

            foreach (var kvp in overrides)
            {
                loggerConfig = loggerConfig.MinimumLevel
                    .Override(kvp.Key, ParseLogEventLevel(kvp.Value, LogEventLevel.Information));
            }

            // File sink
            loggerConfig = loggerConfig.WriteTo
                .File(
                    path: filePath,
                    rollingInterval: rollingInterval,
                    outputTemplate: fileTemplate,
                    retainedFileCountLimit: retainedCount,
                    fileSizeLimitBytes: sizeLimit,
                    rollOnFileSizeLimit: config.ArchiveOnFileSizeLimit,
                    shared: true);

            // Console sink
            if (config.EnableConsoleLog)
            {
                loggerConfig = loggerConfig.WriteTo.Console(outputTemplate: config.ConsoleLogTemplate);
            }

            return loggerConfig;
        }

        public static RollingInterval ParseRollingInterval(string value)
        {
            return value?.ToLower() switch
            {
                "hour" => RollingInterval.Hour,
                "month" => RollingInterval.Month,
                "year" => RollingInterval.Year,
                "infinite" => RollingInterval.Infinite,
                _ => RollingInterval.Day
            };
        }

        public static LogEventLevel ParseLogEventLevel(
            string value,
            LogEventLevel defaultLevel = LogEventLevel.Information)
        {
            return value?.ToLower() switch
            {
                "verbose" => LogEventLevel.Verbose,
                "debug" => LogEventLevel.Debug,
                "information" => LogEventLevel.Information,
                "warning" => LogEventLevel.Warning,
                "error" => LogEventLevel.Error,
                "fatal" => LogEventLevel.Fatal,
                _ => defaultLevel
            };
        }
    }
}