using AccountManagement.Domains.Privilege.Function;
using AppSetting;
using Core.EnumModels;
using Microsoft.EntityFrameworkCore;

namespace ServiBotSystemInitialization.Seeder.Privilege
{
    public class WSSSystemFunctionSeeder
    {
        public static List<SystemGroupFunction> SystemGroupFunctions()
        {
            var gfunctions = new List<SystemGroupFunction>
            {
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Application,
                    Name = eSystemGroupFunction.Application.ToString(),
                    Level = 1,
                    Icon = "mat_outline:apps",
                    Description = "Ứng dụng",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Individual,
                    Name = eSystemGroupFunction.Individual.ToString(),
                    Level = 2,
                    Icon = "mat_outline:person",
                    Description = "Cá nhân",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    Name = eSystemGroupFunction.Management.ToString(),
                    Level = 3,
                    Icon = "mat_outline:settings",
                    Description = "Quản lý",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Monitoring,
                    Name = eSystemGroupFunction.Monitoring.ToString(),
                    Level = 4,
                    Icon = "mat_outline:monitor",
                    Description = "Giám sát",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Report,
                    Name = eSystemGroupFunction.Report.ToString(),
                    Level = 5,
                    Icon = "mat_outline:assessment",
                    Description = "Báo cáo",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemGroupFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.System,
                    Name = eSystemGroupFunction.System.ToString(),
                    Level = 999,
                    Icon = "mat_outline:build",
                    Description = "Hệ thống",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                }
            };

            return gfunctions;
        }

        public static List<SystemFunction> SystemFunctions()
        {
            var functions = new List<SystemFunction>
            {
                #region "Application"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Application,
                    SystemFunctionId = (int)eSystemFunction.Dashboard,
                    Name = eSystemFunction.Dashboard.ToString(),
                    Level = (int)eSystemFunction.Dashboard,
                    Icon = "mat_outline:dashboard",
                    Description = "Giám sát tổng thể hệ thống",
                    Route = "/application/dashboard",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Application,
                    SystemFunctionId = (int)eSystemFunction.RobotMonitor,
                    Name = eSystemFunction.RobotMonitor.ToString(),
                    Level = (int)eSystemFunction.RobotMonitor,
                    Icon = "mat_outline:smart_toy",
                    Description = "Màn hình giám sát robot",
                    Route = "/application/robot-monitor",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion

                #region "Individual"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Individual,
                    SystemFunctionId = (int)eSystemFunction.PersonalInfo,
                    Name = eSystemFunction.PersonalInfo.ToString(),
                    Level = (int)eSystemFunction.PersonalInfo,
                    Icon = "mat_outline:person",
                    Description = "Thông tin cá nhân",
                    Route = "/individual/info",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Individual,
                    SystemFunctionId = (int)eSystemFunction.PersonalActivity,
                    Name = eSystemFunction.PersonalActivity.ToString(),
                    Level = (int)eSystemFunction.PersonalActivity,
                    Icon = "mat_outline:history",
                    Description = "Hoạt động cá nhân",
                    Route = "/individual/activity",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Individual,
                    SystemFunctionId = (int)eSystemFunction.Logout,
                    Name = eSystemFunction.Logout.ToString(),
                    Level = (int)eSystemFunction.Logout,
                    Icon = "mat_outline:logout",
                    Description = "Đăng xuất",
                    Route = "/individual/logout",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion

                #region "Management"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.OrganizationManagement,
                    Name = eSystemFunction.OrganizationManagement.ToString(),
                    Level = (int)eSystemFunction.OrganizationManagement,
                    Icon = "mat_outline:corporate_fare",
                    Description = "Quản lý tổ chức",
                    Route = "/management/organization",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.AccountGroupManagement,
                    Name = eSystemFunction.AccountGroupManagement.ToString(),
                    Level = (int)eSystemFunction.AccountGroupManagement,
                    Icon = "mat_outline:group",
                    Description = "Quản lý nhóm tài khoản",
                    Route = "/management/account-group",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.AccountManagement,
                    Name = eSystemFunction.AccountManagement.ToString(),
                    Level = (int)eSystemFunction.AccountManagement,
                    Icon = "mat_outline:manage_accounts",
                    Description = "Quản lý tài khoản",
                    Route = "/management/account",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.RobotManagement,
                    Name = eSystemFunction.RobotManagement.ToString(),
                    Level = (int)eSystemFunction.RobotManagement,
                    Icon = "mat_outline:smart_toy",
                    Description = "Quản lý Robot",
                    Route = "/management/robot",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.PrisonManagement,
                    Name = eSystemFunction.PrisonManagement.ToString(),
                    Level = (int)eSystemFunction.PrisonManagement,
                    Icon = "mat_outline:domain",
                    Description = "Quản lý Trại giam",
                    Route = "/management/prison",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.PatrolZoneManagement,
                    Name = eSystemFunction.PatrolZoneManagement.ToString(),
                    Level = (int)eSystemFunction.PatrolZoneManagement,
                    Icon = "mat_outline:map",
                    Description = "Quản lý Vùng tuần tra",
                    Route = "/management/patrol-zone",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.MapManagement,
                    Name = eSystemFunction.MapManagement.ToString(),
                    Level = (int)eSystemFunction.MapManagement,
                    Icon = "mat_outline:layers",
                    Description = "Quản lý bản đồ",
                    Route = "/management/map",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.PatrolScenarioManagement,
                    Name = eSystemFunction.PatrolScenarioManagement.ToString(),
                    Level = (int)eSystemFunction.PatrolScenarioManagement,
                    Icon = "mat_outline:directions_walk",
                    Description = "Quản lý kịch bản tuần tra",
                    Route = "/management/patrol-scenario",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Management,
                    SystemFunctionId = (int)eSystemFunction.CameraManagement,
                    Name = eSystemFunction.CameraManagement.ToString(),
                    Level = (int)eSystemFunction.CameraManagement,
                    Icon = "mat_outline:videocam",
                    Description = "Quản lý camera",
                    Route = "/management/camera",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion

                #region "Monitoring"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Monitoring,
                    SystemFunctionId = (int)eSystemFunction.PatrolHistory,
                    Name = eSystemFunction.PatrolHistory.ToString(),
                    Level = (int)eSystemFunction.PatrolHistory,
                    Icon = "mat_outline:history",
                    Description = "Lịch sử tuần tra",
                    Route = "/monitoring/patrol-history",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Monitoring,
                    SystemFunctionId = (int)eSystemFunction.EventHistory,
                    Name = eSystemFunction.EventHistory.ToString(),
                    Level = (int)eSystemFunction.EventHistory,
                    Icon = "mat_outline:event_note",
                    Description = "Lịch sử sự kiện",
                    Route = "/monitoring/event-history",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Monitoring,
                    SystemFunctionId = (int)eSystemFunction.RobotHealthMonitor,
                    Name = eSystemFunction.RobotHealthMonitor.ToString(),
                    Level = (int)eSystemFunction.RobotHealthMonitor,
                    Icon = "mat_outline:health_and_safety",
                    Description = "Giám sát sức khỏe robot",
                    Route = "/monitoring/robot-health",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion

                #region "Report"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Report,
                    SystemFunctionId = (int)eSystemFunction.PatrolHistoryReport,
                    Name = eSystemFunction.PatrolHistoryReport.ToString(),
                    Level = (int)eSystemFunction.PatrolHistoryReport,
                    Icon = "mat_outline:summarize",
                    Description = "Báo cáo lịch sử tuần tra",
                    Route = "/report/patrol-history",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.Report,
                    SystemFunctionId = (int)eSystemFunction.RobotHealthReport,
                    Name = eSystemFunction.RobotHealthReport.ToString(),
                    Level = (int)eSystemFunction.RobotHealthReport,
                    Icon = "mat_outline:analytics",
                    Description = "Báo cáo sức khỏe robot",
                    Route = "/report/robot-health",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion

                #region "System"
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.System,
                    SystemFunctionId = (int)eSystemFunction.SystemConfiguration,
                    Name = eSystemFunction.SystemConfiguration.ToString(),
                    Level = (int)eSystemFunction.SystemConfiguration,
                    Icon = "mat_outline:settings",
                    Description = "Cấu hình hệ thống",
                    Route = "/system/configuration",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.System,
                    SystemFunctionId = (int)eSystemFunction.UserManual,
                    Name = eSystemFunction.UserManual.ToString(),
                    Level = (int)eSystemFunction.UserManual,
                    Icon = "mat_outline:menu_book",
                    Description = "Hướng dẫn sử dụng",
                    Route = "/system/user-manual",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                new SystemFunction
                {
                    SystemGroupFunctionId = (int)eSystemGroupFunction.System,
                    SystemFunctionId = (int)eSystemFunction.SystemInfo,
                    Name = eSystemFunction.SystemInfo.ToString(),
                    Level = (int)eSystemFunction.SystemInfo,
                    Icon = "mat_outline:info",
                    Description = "Thông tin hệ thống",
                    Route = "/system/info",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
                #endregion
            };

            return functions;
        }

        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SystemGroupFunction>().HasData(SystemGroupFunctions());
            modelBuilder.Entity<SystemFunction>().HasData(SystemFunctions());
        }
    }
}
