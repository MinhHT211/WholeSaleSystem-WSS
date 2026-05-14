using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiBotSystemInitialization.Migrations.WSS_SystemManagement
{
    /// <inheritdoc />
    public partial class _00001_initial_system_schema_db : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "System");

            migrationBuilder.EnsureSchema(
                name: "Information");

            migrationBuilder.CreateTable(
                name: "SystemInfo",
                schema: "System",
                columns: table => new
                {
                    SystemInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemInfo", x => x.SystemInfoId);
                });

            migrationBuilder.CreateTable(
                name: "SystemSetting",
                schema: "Information",
                columns: table => new
                {
                    SystemSettingId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfigKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConfigValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConfigGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSetting", x => x.SystemSettingId);
                });

            migrationBuilder.CreateTable(
                name: "VersionInfo",
                schema: "System",
                columns: table => new
                {
                    VersionInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Major = table.Column<int>(type: "int", nullable: false),
                    Minor = table.Column<int>(type: "int", nullable: false),
                    Patch = table.Column<int>(type: "int", nullable: false),
                    ReleaseNote = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionInfo", x => x.VersionInfoId);
                });

            migrationBuilder.CreateTable(
                name: "SystemInfoExtra",
                schema: "System",
                columns: table => new
                {
                    SystemInfoExtraId = table.Column<long>(type: "bigint", nullable: false),
                    InfoExtraKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoExtraValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SystemInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemInfoExtra", x => x.SystemInfoExtraId);
                    table.ForeignKey(
                        name: "FK_SystemInfoExtra_SystemInfo_SystemInfoId",
                        column: x => x.SystemInfoId,
                        principalSchema: "System",
                        principalTable: "SystemInfo",
                        principalColumn: "SystemInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "System",
                table: "SystemInfo",
                columns: new[] { "SystemInfoId", "Active", "Archive", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[] { 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "ServiBotSystem", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                schema: "Information",
                table: "SystemSetting",
                columns: new[] { "SystemSettingId", "Active", "Archive", "ConfigGroup", "ConfigKey", "ConfigValue", "CreatedAt", "Description", "UpdatedAt" },
                values: new object[,]
                {
                    { 1L, true, false, "Patrol", "PatrolIntervalMinutes", "30", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Khoảng thời gian giữa các lần tuần tra (phút)", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2L, true, false, "Alert", "AlertCooldownSeconds", "60", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thời gian chờ giữa các cảnh báo liên tiếp (giây)", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3L, true, false, "Robot", "RobotBatteryLowThreshold", "20", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ngưỡng pin thấp của robot (%)", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "System",
                table: "SystemInfoExtra",
                columns: new[] { "SystemInfoExtraId", "Active", "Archive", "CreatedAt", "Description", "InfoExtraKey", "InfoExtraValue", "SystemInfoId", "UpdatedAt" },
                values: new object[,]
                {
                    { 10001L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Title", "ServiBot system - v1.0", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10002L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Description", "ServiBot management system", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10003L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Favicon", "images/logo/servibot-logo.png", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10004L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Logo", "images/logo/servibot-logo.png", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10005L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Keywords", "ServiBot management system", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10006L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Theme", "theme-default", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10007L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Realm", "servibot", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SystemInfoExtra_SystemInfoId",
                schema: "System",
                table: "SystemInfoExtra",
                column: "SystemInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_ConfigKey",
                schema: "Information",
                table: "SystemSetting",
                column: "ConfigKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemInfoExtra",
                schema: "System");

            migrationBuilder.DropTable(
                name: "SystemSetting",
                schema: "Information");

            migrationBuilder.DropTable(
                name: "VersionInfo",
                schema: "System");

            migrationBuilder.DropTable(
                name: "SystemInfo",
                schema: "System");
        }
    }
}
