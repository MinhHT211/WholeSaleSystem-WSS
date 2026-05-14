using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiBotSystemInitialization.Migrations.WSS_AccountManagement
{
    /// <inheritdoc />
    public partial class _00001_initial_account_schema_db : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "History");

            migrationBuilder.EnsureSchema(
                name: "Individual");

            migrationBuilder.EnsureSchema(
                name: "Privilege");

            migrationBuilder.EnsureSchema(
                name: "Auth");

            migrationBuilder.CreateTable(
                name: "AccountGroupInfo",
                schema: "Individual",
                columns: table => new
                {
                    AccountGroupInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    OrganizationInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountGroupInfo", x => x.AccountGroupInfoId);
                });

            migrationBuilder.CreateTable(
                name: "AccountInfo",
                schema: "Individual",
                columns: table => new
                {
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountGUID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrganizationInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountInfo", x => x.AccountInfoId);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                schema: "Privilege",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "SystemGroupFunction",
                schema: "Privilege",
                columns: table => new
                {
                    SystemGroupFunctionId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemGroupFunction", x => x.SystemGroupFunctionId);
                });

            migrationBuilder.CreateTable(
                name: "AccountGroupInfoExtra",
                schema: "Individual",
                columns: table => new
                {
                    AccountGroupInfoExtraId = table.Column<long>(type: "bigint", nullable: false),
                    InfoExtraKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    InfoExtraValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountGroupInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountGroupInfoExtra", x => x.AccountGroupInfoExtraId);
                    table.ForeignKey(
                        name: "FK_AccountGroupInfoExtra_AccountGroupInfo_AccountGroupInfoId",
                        column: x => x.AccountGroupInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountGroupInfo",
                        principalColumn: "AccountGroupInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountActivityHistory",
                schema: "History",
                columns: table => new
                {
                    AccountActivityHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Method = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Request = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Response = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceIp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BindingModelJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountActivityHistory", x => x.AccountActivityHistoryId);
                    table.ForeignKey(
                        name: "FK_AccountActivityHistory_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountInfoExtra",
                schema: "Individual",
                columns: table => new
                {
                    AccountInfoExtraId = table.Column<long>(type: "bigint", nullable: false),
                    InfoExtraKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    InfoExtraValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountInfoExtra", x => x.AccountInfoExtraId);
                    table.ForeignKey(
                        name: "FK_AccountInfoExtra_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountRelationship",
                schema: "Individual",
                columns: table => new
                {
                    AccountRelationshipId = table.Column<long>(type: "bigint", nullable: false),
                    AccountGroupInfoId = table.Column<long>(type: "bigint", nullable: false),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    MaturityDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountRelationship", x => x.AccountRelationshipId);
                    table.ForeignKey(
                        name: "FK_AccountRelationship_AccountGroupInfo_AccountGroupInfoId",
                        column: x => x.AccountGroupInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountGroupInfo",
                        principalColumn: "AccountGroupInfoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountRelationship_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PasswordToken",
                schema: "Auth",
                columns: table => new
                {
                    PasswordTokenId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordToken", x => x.PasswordTokenId);
                    table.ForeignKey(
                        name: "FK_PasswordToken_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                schema: "Auth",
                columns: table => new
                {
                    RefreshTokenId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HardwareInfo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_RefreshToken_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VerificationCode",
                schema: "Auth",
                columns: table => new
                {
                    VerificationCodeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationCode", x => x.VerificationCodeId);
                    table.ForeignKey(
                        name: "FK_VerificationCode_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SystemFunction",
                schema: "Privilege",
                columns: table => new
                {
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: false),
                    SystemGroupFunctionId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Route = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsInternalComplex = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemFunction", x => x.SystemFunctionId);
                    table.ForeignKey(
                        name: "FK_SystemFunction_SystemGroupFunction_SystemGroupFunctionId",
                        column: x => x.SystemGroupFunctionId,
                        principalSchema: "Privilege",
                        principalTable: "SystemGroupFunction",
                        principalColumn: "SystemGroupFunctionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountGroupSystemRole",
                schema: "Privilege",
                columns: table => new
                {
                    AccountGroupSystemRoleId = table.Column<long>(type: "bigint", nullable: false),
                    AccountGroupInfoId = table.Column<long>(type: "bigint", nullable: false),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountGroupSystemRole", x => x.AccountGroupSystemRoleId);
                    table.ForeignKey(
                        name: "FK_AccountGroupSystemRole_AccountGroupInfo_AccountGroupInfoId",
                        column: x => x.AccountGroupInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountGroupInfo",
                        principalColumn: "AccountGroupInfoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountGroupSystemRole_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "Privilege",
                        principalTable: "Permission",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountGroupSystemRole_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "Privilege",
                        principalTable: "SystemFunction",
                        principalColumn: "SystemFunctionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountSystemRole",
                schema: "Privilege",
                columns: table => new
                {
                    AccountSystemRoleId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountInfoId = table.Column<long>(type: "bigint", nullable: false),
                    SystemFunctionId = table.Column<long>(type: "bigint", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Archive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountSystemRole", x => x.AccountSystemRoleId);
                    table.ForeignKey(
                        name: "FK_AccountSystemRole_AccountInfo_AccountInfoId",
                        column: x => x.AccountInfoId,
                        principalSchema: "Individual",
                        principalTable: "AccountInfo",
                        principalColumn: "AccountInfoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountSystemRole_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "Privilege",
                        principalTable: "Permission",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountSystemRole_SystemFunction_SystemFunctionId",
                        column: x => x.SystemFunctionId,
                        principalSchema: "Privilege",
                        principalTable: "SystemFunction",
                        principalColumn: "SystemFunctionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Individual",
                table: "AccountGroupInfo",
                columns: new[] { "AccountGroupInfoId", "Active", "Archive", "Code", "CreatedAt", "Description", "Name", "OrganizationInfoId", "RoleId", "UpdatedAt" },
                values: new object[] { 1L, true, false, "admin_group", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Nhóm quản trị hệ thống", 0L, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                schema: "Individual",
                table: "AccountInfo",
                columns: new[] { "AccountInfoId", "AccountGUID", "Active", "Archive", "CreatedAt", "DateOfBirth", "Description", "OrganizationInfoId", "Password", "UpdatedAt", "Username" },
                values: new object[] { 1L, "b5a1c2d3-e4f5-6789-abcd-ef0123456789", true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 0L, "AQAAAAEAACcQAAAAEDjZ7h3ykBOyWLTgBID/GYiunFfLhyfFIAUX8Av40OU6GDjyvAmt2i8qeEnomF2NeA==", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" });

            migrationBuilder.InsertData(
                schema: "Privilege",
                table: "Permission",
                columns: new[] { "PermissionId", "Name" },
                values: new object[,]
                {
                    { 1, "View" },
                    { 2, "Update" }
                });

            migrationBuilder.InsertData(
                schema: "Privilege",
                table: "SystemGroupFunction",
                columns: new[] { "SystemGroupFunctionId", "Active", "Archive", "CreatedAt", "Description", "Icon", "Level", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ứng dụng", "mat_outline:apps", 1, "Application", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cá nhân", "mat_outline:person", 2, "Individual", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý", "mat_outline:settings", 3, "Management", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giám sát", "mat_outline:monitor", 4, "Monitoring", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Báo cáo", "mat_outline:assessment", 5, "Report", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 999L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hệ thống", "mat_outline:build", 999, "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "Individual",
                table: "AccountGroupInfoExtra",
                columns: new[] { "AccountGroupInfoExtraId", "AccountGroupInfoId", "Active", "Archive", "CreatedAt", "Description", "InfoExtraKey", "InfoExtraValue", "UpdatedAt" },
                values: new object[,]
                {
                    { 10001L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "SystemAccess", "1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10002L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "AdminGroup", "True", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10003L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "LimitFailureLoginTime", "2147483647", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "Individual",
                table: "AccountInfoExtra",
                columns: new[] { "AccountInfoExtraId", "AccountInfoId", "Active", "Archive", "CreatedAt", "Description", "InfoExtraKey", "InfoExtraValue", "UpdatedAt" },
                values: new object[,]
                {
                    { 10003L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "MultipleAccess", "True", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10100L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Name", "Administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10101L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "FullName", "WSS system administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10105L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Email", "WSS system administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10106L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Phone", "Administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "Individual",
                table: "AccountRelationship",
                columns: new[] { "AccountRelationshipId", "AccountGroupInfoId", "AccountInfoId", "Active", "Archive", "CreatedAt", "Description", "MaturityDate", "UpdatedAt" },
                values: new object[] { 1000001L, 1L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", new DateTime(2999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                schema: "Privilege",
                table: "SystemFunction",
                columns: new[] { "SystemFunctionId", "Active", "Archive", "CreatedAt", "Description", "Icon", "IsInternalComplex", "Level", "Name", "Route", "SystemGroupFunctionId", "UpdatedAt" },
                values: new object[,]
                {
                    { 101L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giám sát tổng thể hệ thống", "mat_outline:dashboard", false, 101, "Dashboard", "/application/dashboard", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình giám sát robot", "mat_outline:smart_toy", false, 102, "RobotMonitor", "/application/robot-monitor", 1L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 201L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thông tin cá nhân", "mat_outline:person", false, 201, "PersonalInfo", "/individual/info", 2L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 202L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoạt động cá nhân", "mat_outline:history", false, 202, "PersonalActivity", "/individual/activity", 2L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 203L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đăng xuất", "mat_outline:logout", false, 203, "Logout", "/individual/logout", 2L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 300L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý tổ chức", "mat_outline:corporate_fare", false, 300, "OrganizationManagement", "/management/organization", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 301L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý nhóm tài khoản", "mat_outline:group", false, 301, "AccountGroupManagement", "/management/account-group", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 302L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý tài khoản", "mat_outline:manage_accounts", false, 302, "AccountManagement", "/management/account", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 303L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý Robot", "mat_outline:smart_toy", false, 303, "RobotManagement", "/management/robot", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 304L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý Trại giam", "mat_outline:domain", false, 304, "PrisonManagement", "/management/prison", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 305L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý Vùng tuần tra", "mat_outline:map", false, 305, "PatrolZoneManagement", "/management/patrol-zone", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 306L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý bản đồ", "mat_outline:layers", false, 306, "MapManagement", "/management/map", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 307L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý kịch bản tuần tra", "mat_outline:directions_walk", false, 307, "PatrolScenarioManagement", "/management/patrol-scenario", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 308L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản lý camera", "mat_outline:videocam", false, 308, "CameraManagement", "/management/camera", 3L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 401L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lịch sử tuần tra", "mat_outline:history", false, 401, "PatrolHistory", "/monitoring/patrol-history", 4L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 402L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lịch sử sự kiện", "mat_outline:event_note", false, 402, "EventHistory", "/monitoring/event-history", 4L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 403L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giám sát sức khỏe robot", "mat_outline:health_and_safety", false, 403, "RobotHealthMonitor", "/monitoring/robot-health", 4L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 501L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Báo cáo lịch sử tuần tra", "mat_outline:summarize", false, 501, "PatrolHistoryReport", "/report/patrol-history", 5L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 502L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Báo cáo sức khỏe robot", "mat_outline:analytics", false, 502, "RobotHealthReport", "/report/robot-health", 5L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99901L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cấu hình hệ thống", "mat_outline:settings", false, 99901, "SystemConfiguration", "/system/configuration", 999L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99902L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hướng dẫn sử dụng", "mat_outline:menu_book", false, 99902, "UserManual", "/system/user-manual", 999L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99903L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thông tin hệ thống", "mat_outline:info", false, 99903, "SystemInfo", "/system/info", 999L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "Privilege",
                table: "AccountGroupSystemRole",
                columns: new[] { "AccountGroupSystemRoleId", "AccountGroupInfoId", "Active", "Archive", "CreatedAt", "Description", "PermissionId", "Role", "SystemFunctionId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1001011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__Dashboard_View", 101L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1001012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__Dashboard_Update", 101L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1001021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__RobotMonitor_View", 102L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1001022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__RobotMonitor_Update", 102L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PersonalInfo_View", 201L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PersonalInfo_Update", 201L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PersonalActivity_View", 202L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PersonalActivity_Update", 202L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002031L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__Logout_View", 203L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002032L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__Logout_Update", 203L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003001L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__OrganizationManagement_View", 300L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003002L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__OrganizationManagement_Update", 300L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__AccountGroupManagement_View", 301L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__AccountGroupManagement_Update", 301L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__AccountManagement_View", 302L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__AccountManagement_Update", 302L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003031L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__RobotManagement_View", 303L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003032L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__RobotManagement_Update", 303L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003041L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PrisonManagement_View", 304L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003042L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PrisonManagement_Update", 304L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003051L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PatrolZoneManagement_View", 305L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003052L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PatrolZoneManagement_Update", 305L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003061L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__MapManagement_View", 306L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003062L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__MapManagement_Update", 306L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003071L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PatrolScenarioManagement_View", 307L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003072L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PatrolScenarioManagement_Update", 307L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003081L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__CameraManagement_View", 308L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003082L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__CameraManagement_Update", 308L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PatrolHistory_View", 401L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PatrolHistory_Update", 401L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__EventHistory_View", 402L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__EventHistory_Update", 402L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004031L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__RobotHealthMonitor_View", 403L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004032L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__RobotHealthMonitor_Update", 403L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1005011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__PatrolHistoryReport_View", 501L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1005012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__PatrolHistoryReport_Update", 501L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1005021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__RobotHealthReport_View", 502L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1005022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__RobotHealthReport_Update", 502L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999011L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__SystemConfiguration_View", 99901L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999012L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__SystemConfiguration_Update", 99901L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999021L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__UserManual_View", 99902L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999022L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__UserManual_Update", 99902L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999031L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, "WSSRole__SystemInfo_View", 99903L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1999032L, 1L, true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, "WSSRole__SystemInfo_Update", 99903L, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IDX_AccountActivityHistory_CreatedAt",
                schema: "History",
                table: "AccountActivityHistory",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AccountActivityHistory_AccountInfoId",
                schema: "History",
                table: "AccountActivityHistory",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IDX_AccountGroupInfo_AccountGroupInfoId",
                schema: "Individual",
                table: "AccountGroupInfo",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IDX_AccountGroupInfoExtra_InfoExtraKey",
                schema: "Individual",
                table: "AccountGroupInfoExtra",
                column: "InfoExtraKey");

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroupInfoExtra_AccountGroupInfoId",
                schema: "Individual",
                table: "AccountGroupInfoExtra",
                column: "AccountGroupInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroupSystemRole_AccountGroupInfoId",
                schema: "Privilege",
                table: "AccountGroupSystemRole",
                column: "AccountGroupInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroupSystemRole_PermissionId",
                schema: "Privilege",
                table: "AccountGroupSystemRole",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroupSystemRole_SystemFunctionId",
                schema: "Privilege",
                table: "AccountGroupSystemRole",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IDX_AccountInfo_AccountGUID",
                schema: "Individual",
                table: "AccountInfo",
                column: "AccountGUID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_AccountInfoExtra_InfoExtraKey",
                schema: "Individual",
                table: "AccountInfoExtra",
                column: "InfoExtraKey");

            migrationBuilder.CreateIndex(
                name: "IX_AccountInfoExtra_AccountInfoId",
                schema: "Individual",
                table: "AccountInfoExtra",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRelationship_AccountGroupInfoId",
                schema: "Individual",
                table: "AccountRelationship",
                column: "AccountGroupInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRelationship_AccountInfoId",
                schema: "Individual",
                table: "AccountRelationship",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountSystemRole_AccountInfoId",
                schema: "Privilege",
                table: "AccountSystemRole",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountSystemRole_PermissionId",
                schema: "Privilege",
                table: "AccountSystemRole",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountSystemRole_SystemFunctionId",
                schema: "Privilege",
                table: "AccountSystemRole",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordToken_AccountInfoId",
                schema: "Auth",
                table: "PasswordToken",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_AccountInfoId",
                schema: "Auth",
                table: "RefreshToken",
                column: "AccountInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_SystemGroupFunctionId",
                schema: "Privilege",
                table: "SystemFunction",
                column: "SystemGroupFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCode_AccountInfoId",
                schema: "Auth",
                table: "VerificationCode",
                column: "AccountInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountActivityHistory",
                schema: "History");

            migrationBuilder.DropTable(
                name: "AccountGroupInfoExtra",
                schema: "Individual");

            migrationBuilder.DropTable(
                name: "AccountGroupSystemRole",
                schema: "Privilege");

            migrationBuilder.DropTable(
                name: "AccountInfoExtra",
                schema: "Individual");

            migrationBuilder.DropTable(
                name: "AccountRelationship",
                schema: "Individual");

            migrationBuilder.DropTable(
                name: "AccountSystemRole",
                schema: "Privilege");

            migrationBuilder.DropTable(
                name: "PasswordToken",
                schema: "Auth");

            migrationBuilder.DropTable(
                name: "RefreshToken",
                schema: "Auth");

            migrationBuilder.DropTable(
                name: "VerificationCode",
                schema: "Auth");

            migrationBuilder.DropTable(
                name: "AccountGroupInfo",
                schema: "Individual");

            migrationBuilder.DropTable(
                name: "Permission",
                schema: "Privilege");

            migrationBuilder.DropTable(
                name: "SystemFunction",
                schema: "Privilege");

            migrationBuilder.DropTable(
                name: "AccountInfo",
                schema: "Individual");

            migrationBuilder.DropTable(
                name: "SystemGroupFunction",
                schema: "Privilege");
        }
    }
}
