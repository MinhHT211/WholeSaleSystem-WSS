using System;
using System.Collections.Generic;
using System.Text;

namespace AppSetting
{
    public static class AppSettingConstants
    {
        public static class EnvironmentName
        {
            public const string Local = "Local";
            public const string Development = "Development";
            public const string Production = "Production";
        }

        public static string DBProviderName = "SqlServer";
        public static int SystemDefault = 1;
        public static DateTime InitialTime = new DateTime(2025, 1, 1);
        public static string SystemName = "WSS";
    }

    public static class LeusHTTPClientName
    {
        public const string AccountManegement = "AccountManegement";
        public const string ShipmentManagement = "ShipmentManagement";
        public const string SystemManagement = "SystemManagement";
        public const string VendorManagement = "VendorManagement";
        public const string OrganizationManagement = "OrganizationManagement";
        public const string ReportManagement = "ReportManagement";
        public const string NotificationManagement = "NotificationManagement";
        public const string BillingManagement = "BillingManagement";
        public const string UspsZone = "UspsZone";
        public const string Gori = "Gori";
        public const string ETower = "ETower";
        public const string Gps = "Gps";
        public const string UnitedBridge = "UnitedBridge";
        public const string Keycloak = "Keycloak";
    }
}