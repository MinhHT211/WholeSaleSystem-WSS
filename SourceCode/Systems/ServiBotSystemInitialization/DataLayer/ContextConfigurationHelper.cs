using AppSetting;
using Microsoft.Extensions.Configuration;

namespace ServiBotSystemInitialization.DataLayer
{
    internal static class ContextConfigurationHelper
    {
        internal static IConfigurationRoot BuildConfiguration()
        {
            var assemblyFolder = AppDomain.CurrentDomain.BaseDirectory;
            var env = DevelopmentMode.EnvironmentName;

            var sharedConfigFolder = Path.GetFullPath(Path.Combine(assemblyFolder, "..", "Configs"));
            if (!Directory.Exists(sharedConfigFolder))
                sharedConfigFolder = Path.Combine(assemblyFolder, "Configs");

            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(assemblyFolder)
                .AddJsonFile(Path.Combine(sharedConfigFolder, "appsettings.json"), optional: true)
                .AddJsonFile(Path.Combine(sharedConfigFolder, $"appsettings.{env}.json"), optional: true)
                .AddJsonFile("Configs/servicesettings.json", optional: true)
                .AddJsonFile($"Configs/servicesettings.{env}.json", optional: true);

            var builtConfig = configBuilder.Build();
            var systemShortName = builtConfig["SystemShortName"];

            if (!string.IsNullOrEmpty(systemShortName))
            {
                var substitutions = builtConfig.AsEnumerable()
                    .Where(kv => kv.Key.StartsWith("ConnectionStrings:", StringComparison.OrdinalIgnoreCase)
                                 && kv.Value?.Contains("{SystemShortName}") == true)
                    .Select(kv => new KeyValuePair<string, string?>(
                        kv.Key,
                        kv.Value!.Replace("{SystemShortName}", systemShortName)))
                    .ToList();

                if (substitutions.Count > 0)
                    configBuilder.AddInMemoryCollection(substitutions);
            }

            return configBuilder.Build();
        }
    }
}
