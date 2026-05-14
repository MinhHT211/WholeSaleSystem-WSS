using AppSetting;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Domains.Information;

namespace ServiBotSystemInitialization.Seeder.System
{
    public class WSSSystemSettingSeeder
    {
        public static List<SystemSetting> SystemSettings()
        {
            var settings = new List<SystemSetting>
            {
                new SystemSetting
                {
                    SystemSettingId = 1,
                    ConfigKey = "PatrolIntervalMinutes",
                    ConfigValue = "30",
                    ConfigGroup = "Patrol",
                    Description = "Khoảng thời gian giữa các lần tuần tra (phút)",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemSetting
                {
                    SystemSettingId = 2,
                    ConfigKey = "AlertCooldownSeconds",
                    ConfigValue = "60",
                    ConfigGroup = "Alert",
                    Description = "Thời gian chờ giữa các cảnh báo liên tiếp (giây)",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemSetting
                {
                    SystemSettingId = 3,
                    ConfigKey = "RobotBatteryLowThreshold",
                    ConfigValue = "20",
                    ConfigGroup = "Robot",
                    Description = "Ngưỡng pin thấp của robot (%)",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
            };

            return settings;
        }

        public static void Seed(ModelBuilder modelBuilder)
        { modelBuilder.Entity<SystemSetting>().HasData(SystemSettings()); }
    }
}
