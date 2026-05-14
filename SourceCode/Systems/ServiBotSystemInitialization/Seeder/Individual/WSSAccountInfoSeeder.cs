using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using AppSetting;
using Common.Core.Utilities.Identity;
using Microsoft.EntityFrameworkCore;

namespace ServiBotSystemInitialization.Seeder.Individual
{
    public class WSSAccountInfoSeeder
    {
        public static List<AccountInfo> AccountInfos()
        {
            var accounts = new List<AccountInfo>();
            accounts.AddRange(WSSSystemAccountSeeder.AccountInfos());

            return accounts;
        }

        public static List<AccountInfoExtra> AccountInfoExtras()
        {
            var infoExtras = new List<AccountInfoExtra>();
            infoExtras.AddRange(WSSSystemAccountSeeder.AccountInfoExtras());

            return infoExtras;
        }

        public static List<AccountRelationship> AccountRelationships()
        {
            var relationships = new List<AccountRelationship>();
            relationships.AddRange(WSSSystemAccountSeeder.AccountRelationships());

            return relationships;
        }

        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountInfo>().HasData(AccountInfos());
            modelBuilder.Entity<AccountInfoExtra>().HasData(AccountInfoExtras());
            modelBuilder.Entity<AccountRelationship>().HasData(AccountRelationships());
        }
    }

    #region "ServiBot system seeder"
    public static class WSSSystemAccountSeeder
    {
        public static List<AccountInfo> AccountInfos()
        {
            var accounts = new List<AccountInfo>()
            {
                new AccountInfo
                {
                    AccountInfoId = 1,
                    AccountGUID = "b5a1c2d3-e4f5-6789-abcd-ef0123456789",
                    Username = "admin",
                    // Pre-computed hash of "Itsvn@123" using PasswordHasher.GenerateIdentityV3Hash
                    Password = "AQAAAAEAACcQAAAAEDjZ7h3ykBOyWLTgBID/GYiunFfLhyfFIAUX8Av40OU6GDjyvAmt2i8qeEnomF2NeA==",
                    OrganizationInfoId = 0,
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                },
            };
            return accounts;
        }

        public static List<AccountInfoExtra> AccountInfoExtras()
        {
            var infoExtras = new List<AccountInfoExtra>();
            foreach (var account in AccountInfos())
            {
                infoExtras.Add(
                    new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    account.AccountInfoId,
                                    (int)eAccountInformationKey.FullName),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.FullName.ToString(),
                        InfoExtraValue = "WSS system administrator",
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime,
                    });
                infoExtras.Add(
                    new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    account.AccountInfoId,
                                    (int)eAccountInformationKey.Name),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.Name.ToString(),
                        InfoExtraValue = "Administrator",
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime,
                    });
                infoExtras.Add(
                    new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    account.AccountInfoId,
                                    (int)eAccountInformationKey.Email),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.Email.ToString(),
                        InfoExtraValue = "WSS system administrator",
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime,
                    });
                infoExtras.Add(
                    new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    account.AccountInfoId,
                                    (int)eAccountInformationKey.Phone),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.Phone.ToString(),
                        InfoExtraValue = "Administrator",
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime,
                    });
                infoExtras.Add(
                    new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    account.AccountInfoId,
                                    (int)eAccountInformationKey.MultipleAccess),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.MultipleAccess.ToString(),
                        InfoExtraValue = true.ToString(),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime,
                    });
            }

            return infoExtras;
        }

        public static List<AccountRelationship> AccountRelationships()
        {
            var relationships = new List<AccountRelationship>();

            relationships.Add(
                new AccountRelationship
                {
                    AccountRelationshipId = IdentityGenerator.GenerateRelationship(1, 1),
                    AccountInfoId = 1,
                    AccountGroupInfoId = 1,
                    MaturityDate = new DateTime(2999, 12, 31),
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime,
                });
            return relationships;
        }
    }
    #endregion
}
