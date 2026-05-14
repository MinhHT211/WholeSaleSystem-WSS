using AppSetting;
using Common.Core.Utilities.Identity;
using Core.Utilities.Helper;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace ServiBotSystemInitialization.Seeder.System
{
    public class WSSSystemInfoSeeder
    {
        public static List<SystemInfo> SystemInfos()
        {
            var systems = new List<SystemInfo>
            {
                new SystemInfo
                {
                    SystemInfoId = (long)eSystemIdentity.ServiBotSystem,
                    Name = StringHelper.ConvertEnumToString(eSystemIdentity.ServiBotSystem.ToString()),
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
            };

            return systems;
        }

        public static List<SystemInfoExtra> SystemInfoExtras()
        {
            var systems = new List<SystemInfoExtra>
            {
                #region "ServiBot system"
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Title),
                    InfoExtraKey = eSystemInformationKey.Title.ToString(),
                    InfoExtraValue = "ServiBot system - v1.0",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Description),
                    InfoExtraKey = eSystemInformationKey.Description.ToString(),
                    InfoExtraValue = "ServiBot management system",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Favicon),
                    InfoExtraKey = eSystemInformationKey.Favicon.ToString(),
                    InfoExtraValue = "images/logo/servibot-logo.png",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Logo),
                    InfoExtraKey = eSystemInformationKey.Logo.ToString(),
                    InfoExtraValue = "images/logo/servibot-logo.png",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Keywords),
                    InfoExtraKey = eSystemInformationKey.Keywords.ToString(),
                    InfoExtraValue = "ServiBot management system",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Theme),
                    InfoExtraKey = eSystemInformationKey.Theme.ToString(),
                    InfoExtraValue = "theme-default",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                new SystemInfoExtra
                {
                    SystemInfoId = (int)eSystemIdentity.ServiBotSystem,
                    SystemInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            (int)eSystemIdentity.ServiBotSystem,
                            (int)eSystemInformationKey.Realm),
                    InfoExtraKey = eSystemInformationKey.Realm.ToString(),
                    InfoExtraValue = "servibot",
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                },
                #endregion
            };

            return systems;
        }

        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SystemInfo>().HasData(SystemInfos());
            modelBuilder.Entity<SystemInfoExtra>().HasData(SystemInfoExtras());
        }
    }
}
