using System;
using System.Collections.Generic;
using System.Text;

namespace AppSetting.Models
{
    public class AppRabbitMQEndpoint
    {
        public string ShipmentRefunded_Endpoint { get; set; }

        public string ShipmentCompleted_Endpoint { get; set; }

        public string ShipmentCompleted_UpdateVendorContract_Endpoint { get; set; }

        public string LabelShipmentHistory_Endpoint { get; set; }
    }
}
