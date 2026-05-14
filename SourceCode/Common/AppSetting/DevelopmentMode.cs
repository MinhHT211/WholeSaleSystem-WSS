using System;
using System.Collections.Generic;
using System.Text;
namespace AppSetting
{
    public static class DevelopmentMode
    {
        /// <summary>
        /// system enviroment of ASPNETCORE_ENVIRONMENT is different "Production" & "Staging" (case-sensitive)
        /// </summary>
        /// <param name="enviroment"></param>
        /// <returns></returns>
        public static bool IsDevelopment => EnvironmentName != AppSettingConstants.EnvironmentName.Production;

        private static string _environmentName = null;
        public static void SetEnvironmentName(string environmentName)
        {
            _environmentName = environmentName;
        }

        public static string EnvironmentName => _environmentName ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        public static bool OnRuntime_IsDebug => Environment.GetEnvironmentVariable("ON_RUNTIME_DEBUG") == "Debug";
        public static bool OnRuntime_IsContainer => Environment.GetEnvironmentVariable("ON_RUNTIME_CONTAINER") == "true";

        public static bool IsEnableInterceptor { get; set; } = true;
        public static bool IsEnableRetryOnFail_InEFCore { get; set; } = false;
    }
}
