namespace CoreLogger
{
    public class CustomLoggerFactory : ICustomLoggerFactory
    {
        private readonly AppConfig _appConfig;

        public CustomLoggerFactory(
            IOptions<AppConfig> appConfig
        )
        {
            _appConfig = appConfig.Value;
        }

        public ILogger CreateLogger(string categoryName, string customMessageFormat = "", string customLogFilePathFormat = "")
        {
            return _CreateLogger(categoryName, customMessageFormat, customLogFilePathFormat);
        }
        public ILogger CreateServiceLogger(string categoryName, string customMessageFormat = "", string customLogFilePathFormat = "")
        {
            return _CreateLogger(categoryName, customMessageFormat, customLogFilePathFormat);
        }

        private ILogger _CreateLogger(string categoryName, string customMessageFormat, string customLogFilePathFormat)
        {
            // Handle null or empty categoryName
            if (string.IsNullOrEmpty(categoryName))
            {
                categoryName = "UnknownCategory";
            }

            var customCategoryName = new Regex(@"\W+").Replace(_appConfig.ServiceName, "") + "_" + new Regex(@"\W+").Replace(categoryName, "") + "_" + DevelopmentMode.EnvironmentName.Substring(0, 3).ToUpper();
            return ICustomLoggerFactory.CreateLoggerConfiguration(customCategoryName,
                                            customMessageFormat: string.IsNullOrEmpty(customMessageFormat) ? ICustomLoggerFactory.GetLogFormat(customCategoryName) : customMessageFormat,
                                            customLogFilePathFormat: string.IsNullOrEmpty(customLogFilePathFormat) ? ICustomLoggerFactory.GetLogFilePathFormat(customCategoryName) : customLogFilePathFormat,
                                            retainedFileCountLimit: 10
                                        ).CreateLogger();
        }
    }
}
