using System;
using System.Collections.Generic;
using System.Text;

namespace AppSetting
{
    public partial class AppConfig
    {
        public int SystemId { get; set; }

        public string SystemShortName { get; set; }

        public string ServiceName { get; set; }

        public string ServiceVersion { get; set; }

        public string Provider { get; set; }

        public CacheTimeoutSetting TimeoutCache { get; set; }

        public AppRabbitMQEndpoint RabbitMQEndpoints { get; set; }
    }
}

