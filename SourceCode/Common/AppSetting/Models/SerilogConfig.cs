namespace AppSetting.Models
{
    public class SerilogConfig
    {
        public string LogFilePath { get; set; } = string.Empty;

        public string LogFileTemplate { get; set; } = string.Empty;

        public string RollingInterval { get; set; } = "Day";

        public int RetainedFileCountLimit { get; set; } = 31;

        public int FileSizeLimitMB { get; set; } = 1024;

        public long FileSizeLimitBytes => FileSizeLimitMB * 1024L * 1024L;

        public bool ArchiveOnFileSizeLimit { get; set; } = true;

        public int MaxRetainedFiles { get; set; } = 10;

        public bool EnableConsoleLog { get; set; } = true;

        public string ConsoleLogTemplate
        {
            get;
            set;
        } = "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}";

        public string MinimumLevel { get; set; } = "Debug";

        public Dictionary<string, string> MinimumLevelOverride { get; set; } = new();
    }
}
