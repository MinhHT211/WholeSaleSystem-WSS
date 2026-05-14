using System;
using System.Collections.Generic;
using System.Text;

namespace AppSetting.Extensions
{
    public static class AppConfigurationExtension
    {
        public static WebApplicationBuilder AddCustomAppConfiguration(
            this WebApplicationBuilder builder,
            string? assemblyFolder,
            string? environmentName = null)
        {
            builder.Host
                .ConfigureAppConfiguration(
                    (hostingContext, config) =>
                    {
                        var env = environmentName ?? DevelopmentMode.EnvironmentName;

                        // Shared config folder: one level up from service binary (production: {SystemShortName}/Configs/)
                        // Fallback to service's own Configs/ for local development
                        var sharedConfigFolder = Path.GetFullPath(Path.Combine(assemblyFolder, "..", "Configs"));
                        if (!Directory.Exists(sharedConfigFolder))
                            sharedConfigFolder = Path.Combine(assemblyFolder, "Configs");

                        config
                            .SetBasePath(assemblyFolder)
                            .AddJsonFile(Path.Combine(sharedConfigFolder, "appsettings.json"), optional: true, reloadOnChange: true)
                            .AddJsonFile(Path.Combine(sharedConfigFolder, "serilog.json"), optional: true, reloadOnChange: true)
                            .AddJsonFile(Path.Combine(sharedConfigFolder, $"appsettings.{env}.json"), optional: true, reloadOnChange: true)
                            .AddJsonFile("Configs/servicesettings.json", optional: true, reloadOnChange: true)
                            .AddJsonFile($"Configs/servicesettings.{env}.json", optional: true, reloadOnChange: true)
                            .AddEnvironmentVariables();

                        var builtConfig = config.Build();
                        var dbPrefix = builtConfig["SystemShortName"];
                        if (!string.IsNullOrEmpty(dbPrefix))
                        {
                            AppSettingConstants.SystemName = dbPrefix;
                            var substitutions = builtConfig.AsEnumerable()
                                .Where(kv => kv.Value?.Contains("{SystemShortName}") == true)
                                .Select(kv => new KeyValuePair<string, string?>(
                                    kv.Key,
                                    kv.Value!.Replace("{SystemShortName}", dbPrefix)))
                                .ToList();

                            if (substitutions.Count > 0)
                                config.AddInMemoryCollection(substitutions);
                        }
                    });

            return builder;
        }
    }
}
