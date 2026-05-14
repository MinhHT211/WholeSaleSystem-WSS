using AppSetting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Text.RegularExpressions;

namespace CoreLogger.Extensions
{
    public static class LoggerExtension
    {
        public static IApplicationBuilder UseCustomLogger(this IApplicationBuilder app)
        {
            var loggerFactory = app.ApplicationServices.GetService<ILoggerFactory>();
            loggerFactory.AddSerilog(dispose: true);
            return app;
        }

        public static IApplicationBuilder UseRequestInputLoggingMiddleware(this IApplicationBuilder app)
        {
            if (DevelopmentMode.IsDevelopment)
            {
                app.UseMiddleware<RequestInputLoggingMiddleware>();
            }

            return app;
        }

        public static WebApplicationBuilder AddCustomLogger(
            this WebApplicationBuilder builder,
            AppConfig appConfig,
            IConfiguration configuration,
            string customMessageFormat = "",
            string customLogFilePathFormat = "")
        {
            builder.Services
                .AddLogging(
                    loggingBuilder =>
                    {
                        loggingBuilder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
                        loggingBuilder.ClearProviders();
                    });

            // Read SerilogConfig from configuration
            var serilogConfig = new SerilogConfig();
            configuration.GetSection("SerilogConfig").Bind(serilogConfig);

            // Create base logger configuration (always writes to file with all log levels)
            var loggerConfig = ICustomLoggerFactory.CreateLoggerConfiguration(
                new Regex(@"\W+").Replace(appConfig.ServiceName, string.Empty) +
                    "_" +
                    DevelopmentMode.EnvironmentName.Substring(0, 3).ToUpper(),
                customMessageFormat: customMessageFormat,
                customLogFilePathFormat: customLogFilePathFormat,
                serilogConfig: serilogConfig);

            Log.Logger = loggerConfig.CreateLogger();
            builder.Services.AddSingleton<Microsoft.Extensions.Logging.ILogger>(new SerilogTypedLogger(Log.Logger));

            builder.Services.AddSingleton<ICustomLoggerFactory, CustomLoggerFactory>();

            return builder;
        }

    }
}




