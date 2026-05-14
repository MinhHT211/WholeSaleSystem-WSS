namespace Core.EnumModels;

public enum eSystemFunction
{
    // Application
    Dashboard = 101,
    RobotMonitor = 102,

    // Personal
    PersonalInfo = 201,
    PersonalActivity = 202,
    Logout = 203,

    // Management
    OrganizationManagement = 300,
    AccountGroupManagement = 301,
    AccountManagement = 302,
    RobotManagement = 303,
    PrisonManagement = 304,
    PatrolZoneManagement = 305,
    MapManagement = 306,
    PatrolScenarioManagement = 307,
    CameraManagement = 308,

    // Monitoring
    PatrolHistory = 401,
    EventHistory = 402,
    RobotHealthMonitor = 403,

    // Report
    PatrolHistoryReport = 501,
    RobotHealthReport = 502,

    // System
    SystemConfiguration = 99901,
    UserManual = 99902,
    SystemInfo = 99903,
}