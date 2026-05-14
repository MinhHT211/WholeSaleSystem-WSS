namespace AccountManagement.DataAccess.Repositories.Individual
{
    public interface IAccountRepository : IBaseRepository<AccountInfo, AccountManagementContext>
    {
        Task<List<AccountInfo>> GetAccountInfos();

        Task<(AccountInfo, SyncKeycloakAccountInfo)> AddOrUpdateAccount(AccountInfo account);

        Task<(bool, SyncKeycloakAccountInfo?)> RemoveAccount(long accountId);

        Task<AccountInfo?> GetAccountById(long accountId);

        Task<AccountInfo?> GetCurrentAccountInfo();

        Task<AccountInfo?> GetAccountByUsername(string username);

        Task<AccountInfo?> GetAccountByEmail(string email);

        Task<(bool, SyncKeycloakChangePasswordInfo?)> UpdatePassword(long accountId, string newPassword);

        Task<bool> VerifyPassword(long accountId, string password);

        Task<(bool, SyncKeycloakChangePasswordInfo?)> ChangePassword(
            long accountId,
            string currentPassword,
            string newPassword);
    }

    public class AccountRepository : BaseRepository<AccountInfo, AccountManagementContext>, IAccountRepository
    {
        public AccountRepository(AccountManagementContext context) : base(context)
        {
        }

        public async Task<(AccountInfo, SyncKeycloakAccountInfo)> AddOrUpdateAccount(AccountInfo account)
        {
            var checkedAccount = await this.context.AccountInfos
                .Where(a => a.AccountInfoId == account.AccountInfoId)
                .Include(a => a.AccountInfoExtras)
                .Include(a => a.AccountRelationships)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            // Build SyncKeycloakAccountInfo for sync to Keycloak
            var syncInfo = new SyncKeycloakAccountInfo
            {
                AccountInfoId = account.AccountInfoId,
                UserName = account.Username,
                IsDeleted = account.Archive,
                AccountGroupInfoIds = account.AccountRelationships.Select(r => (int)r.AccountGroupInfoId).ToList()
            };

            if (checkedAccount == null)
            {
                // CREATE NEW ACCOUNT
                var newAccount = new AccountInfo
                {
                    Active = true,
                    Archive = false,

                    Username = account.Username,
                    Password = PasswordHasher.GenerateIdentityV3Hash(account.Password),
                    DateOfBirth = account.DateOfBirth,
                    OrganizationInfoId = account.OrganizationInfoId,
                    AccountGUID = Guid.NewGuid().ToString(),
                };

                this.context.AccountInfos.Add(newAccount);
                this.context.SaveChanges();

                // Update syncInfo with new accountId
                syncInfo.AccountInfoId = newAccount.AccountInfoId;
                syncInfo.Password = account.Password; // Plain password for Keycloak
                syncInfo.IsPasswordSet = true;

                //Insert extras
                //Declare default extras
                var settings = CreateAccountExtraInfos(newAccount.AccountInfoId);
                this.context.AccountInfoExtras.AddRange(settings);

                foreach (var infoExtra in account.AccountInfoExtras)
                {
                    //Email v� s? di?n tho?i
                    if (infoExtra.InfoExtraKey == eAccountInformationKey.Email.ToString() ||
                        infoExtra.InfoExtraKey == eAccountInformationKey.Phone.ToString())
                    {
                        Enum.TryParse(infoExtra.InfoExtraKey, out eAccountInformationKey key);
                        infoExtra.AccountInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(
                            newAccount.AccountInfoId,
                            (int)key);
                        infoExtra.AccountInfoId = newAccount.AccountInfoId;
                        infoExtra.Active = true;
                        infoExtra.Archive = false;
                        infoExtra.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        infoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        context.AccountInfoExtras.Add(infoExtra);
                    }
                    else if (infoExtra.InfoExtraValue != string.Empty)
                    {
                        //Set l?i gi� tr? cho di?u ki?n thay d?i m?t kh?u
                        if (infoExtra.InfoExtraKey == eAccountInformationKey.IsChangePassword.ToString() &&
                            infoExtra.InfoExtraValue == "True")
                        {
                            infoExtra.InfoExtraValue = "False";
                        }

                        Enum.TryParse(infoExtra.InfoExtraKey, out eAccountInformationKey key);
                        infoExtra.AccountInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(
                            newAccount.AccountInfoId,
                            (int)key);
                        infoExtra.AccountInfoId = newAccount.AccountInfoId;
                        infoExtra.Active = true;
                        infoExtra.Archive = false;
                        infoExtra.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        infoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        context.AccountInfoExtras.Add(infoExtra);
                    }
                }

                //Insert Relationships
                foreach (var relationship in account.AccountRelationships)
                {
                    relationship.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                    relationship.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                    relationship.Active = true;
                    relationship.Archive = false;

                    relationship.AccountRelationshipId =
                        IdentityGenerator.GenerateRelationship(
                        relationship.AccountGroupInfoId,
                        newAccount.AccountInfoId);
                    relationship.AccountGroupInfoId = relationship.AccountGroupInfoId;
                    relationship.AccountInfoId = newAccount.AccountInfoId;
                    relationship.MaturityDate = new DateTime(2999, 12, 31);
                    this.context.AccountRelationships.Add(relationship);
                }

                this.context.SaveChanges();
                return (newAccount, syncInfo);
            }
            else
            {
                // UPDATE EXISTING ACCOUNT
                // Track removed group relationships for Keycloak sync
                var existingGroupIds = checkedAccount.AccountRelationships
                    .Select(r => (int)r.AccountGroupInfoId)
                    .ToList();
                var newGroupIds = account.AccountRelationships.Select(r => (int)r.AccountGroupInfoId).ToList();

                syncInfo.RemovedAccountGroupInfoIds = existingGroupIds
                    .Except(newGroupIds)
                    .ToList();
                syncInfo.AccountGroupInfoIds = newGroupIds;
                syncInfo.IsPasswordSet = false;

                checkedAccount.Active = account.Active;
                checkedAccount.Archive = account.Archive;
                checkedAccount.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);

                syncInfo.IsDeleted = checkedAccount.Archive;

                if (!checkedAccount.Archive)
                {
                    // Update exist account
                    checkedAccount.DateOfBirth = account.DateOfBirth;
                    checkedAccount.OrganizationInfoId = account.OrganizationInfoId;

                    //Update extras
                    foreach (var infoExtra in account.AccountInfoExtras)
                    {
                        //Email v� s? di?n tho?i
                        if (infoExtra.InfoExtraKey == eAccountInformationKey.Email.ToString() ||
                            infoExtra.InfoExtraKey == eAccountInformationKey.Phone.ToString())
                        {
                            var checkInfoExtraNew = checkedAccount.AccountInfoExtras
                                .SingleOrDefault(
                                    i => i.InfoExtraKey == infoExtra.InfoExtraKey &&
                                        i.AccountInfoId == checkedAccount.AccountInfoId);
                            if (checkInfoExtraNew != null)
                            {
                                checkInfoExtraNew.InfoExtraValue = infoExtra.InfoExtraValue;
                                checkInfoExtraNew.UpdatedAt = DateTime.SpecifyKind(
                                    DateTime.Now,
                                    DateTimeKind.Unspecified);
                                context.AccountInfoExtras.Update(checkInfoExtraNew);
                            }
                            continue;
                        }

                        //Set l?i gi� tr? cho di?u ki?n thay d?i m?t kh?u
                        if (infoExtra.InfoExtraKey == eAccountInformationKey.IsChangePassword.ToString() &&
                            infoExtra.InfoExtraValue == "True")
                        {
                            checkedAccount.Password = PasswordHasher.GenerateIdentityV3Hash(account.Password);
                            syncInfo.Password = account.Password; // Plain password for Keycloak
                            syncInfo.IsPasswordSet = true;
                            infoExtra.InfoExtraValue = "False";
                        }

                        var checkInfoExtra = checkedAccount.AccountInfoExtras
                            .SingleOrDefault(
                                i => i.InfoExtraKey == infoExtra.InfoExtraKey &&
                                    i.AccountInfoId == checkedAccount.AccountInfoId);

                        if (checkInfoExtra != null && infoExtra.InfoExtraValue != string.Empty)
                        {
                            checkInfoExtra.InfoExtraValue = infoExtra.InfoExtraValue;
                            checkInfoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                            context.AccountInfoExtras.Update(checkInfoExtra);
                        }
                        else
                        {
                            if (infoExtra.InfoExtraValue != string.Empty)
                            {
                                Enum.TryParse(infoExtra.InfoExtraKey, out eAccountInformationKey key);
                                infoExtra.AccountInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(
                                    checkedAccount.AccountInfoId,
                                    (int)key);
                                infoExtra.AccountInfoId = checkedAccount.AccountInfoId;
                                infoExtra.Active = true;
                                infoExtra.Archive = false;
                                infoExtra.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                                infoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                                context.AccountInfoExtras.Add(infoExtra);
                            }
                        }
                    }

                    //Update Relationships
                    //X�a c�c relationship ko c�n t?n t?i
                    foreach (var groupInfo in checkedAccount.AccountRelationships)
                    {
                        var checkGroupInfoDelete = account.AccountRelationships
                            .Where(x => x.AccountGroupInfoId == groupInfo.AccountGroupInfoId)
                            .FirstOrDefault();
                        if (checkGroupInfoDelete == null)
                        {
                            this.context.AccountRelationships.Remove(groupInfo);
                        }
                    }
                    //Th�m c�c relationship m?i
                    foreach (var newRelationship in account.AccountRelationships)
                    {
                        if (newRelationship.AccountRelationshipId == 0)
                        {
                            newRelationship.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                            newRelationship.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                            newRelationship.Active = true;
                            newRelationship.Archive = false;

                            newRelationship.AccountRelationshipId =
                                IdentityGenerator.GenerateRelationship(
                                newRelationship.AccountGroupInfoId,
                                checkedAccount.AccountInfoId);
                            newRelationship.AccountGroupInfoId = newRelationship.AccountGroupInfoId;
                            newRelationship.AccountInfoId = checkedAccount.AccountInfoId;
                            newRelationship.MaturityDate = new DateTime(2999, 12, 31);
                            this.context.AccountRelationships.Add(newRelationship);
                        }
                    }
                }

                this.context.AccountInfos.Update(checkedAccount);
                this.context.SaveChanges();
                return (checkedAccount, syncInfo);
            }
        }

        public async Task<(bool, SyncKeycloakAccountInfo?)> RemoveAccount(long accountId)
        {
            var account = await this.context.AccountInfos
                .Where(a => a.AccountInfoId == accountId)
                .Include(a => a.AccountInfoExtras)
                .Include(a => a.AccountRelationships)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            if (account == null)
            {
                return (false, null);
            }

            var syncInfo = new SyncKeycloakAccountInfo
            {
                AccountInfoId = account.AccountInfoId,
                UserName = account.Username,
                IsDeleted = true,
                AccountGroupInfoIds = account.AccountRelationships.Select(r => (int)r.AccountGroupInfoId).ToList(),
            };

            var accountInfoExtras = this.context.AccountInfoExtras
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var accountRelationships = this.context.AccountRelationships
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var accountSystemRoles = this.context.AccountSystemRoles
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var refreshTokens = this.context.RefreshTokens
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var passwordTokens = this.context.PasswordTokens
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var verificationCodes = this.context.VerificationCodes
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();
            var activityHistories = this.context.AccountActivityHistories
                .IgnoreQueryFilters()
                .Where(x => x.AccountInfoId == accountId)
                .ToList();

            this.context.AccountInfoExtras.RemoveRange(accountInfoExtras);
            this.context.AccountRelationships.RemoveRange(accountRelationships);
            this.context.AccountSystemRoles.RemoveRange(accountSystemRoles);
            this.context.RefreshTokens.RemoveRange(refreshTokens);
            this.context.PasswordTokens.RemoveRange(passwordTokens);
            this.context.VerificationCodes.RemoveRange(verificationCodes);
            this.context.AccountActivityHistories.RemoveRange(activityHistories);
            this.context.AccountInfos.Remove(account);
            this.context.SaveChanges();

            return (true, syncInfo);
        }

        private List<AccountInfoExtra> CreateAccountExtraInfos(long accountId)
        {
            var settings = new List<AccountInfoExtra>();
            settings.Add(
                new AccountInfoExtra
                {
                    AccountInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                                accountId,
                                (int)eAccountInformationKey.MultipleAccess),
                    AccountInfoId = accountId,
                    InfoExtraKey = eAccountInformationKey.MultipleAccess.ToString(),
                    InfoExtraValue = true.ToString(),
                });
            return settings;
        }

        public async Task<AccountInfo?> GetAccountById(long accountId)
        {
            var account = await this.context.AccountInfos
                .Where(a => a.AccountInfoId == accountId)
                .Include(a => a.AccountInfoExtras)
                .Include(a => a.AccountRelationships)
                //.AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            return account;
        }

        public async Task<AccountInfo?> GetCurrentAccountInfo()
        {
            var account = await this.context.AccountInfos
                .Include(a => a.AccountInfoExtras)
                .Include(a => a.AccountRelationships)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            return account;
        }

        public async Task<List<AccountInfo>> GetAccountInfos()
        {
            var accounts = await this.context.AccountInfos
                .Include(a => a.AccountInfoExtras)
                .Include(a => a.AccountRelationships)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .ToListAsync();

            return accounts;
        }

        public async Task<AccountInfo?> GetAccountByUsername(string username)
        { return await this.context.AccountInfos.Where(a => a.Username == username).FirstOrDefaultAsync(); }

        public async Task<AccountInfo?> GetAccountByEmail(string email)
        {
            var accountWithEmail = await this.context.AccountInfoExtras
                .Where(e => e.InfoExtraKey == eAccountInformationKey.Email.ToString() && e.InfoExtraValue == email)
                .Include(e => e.AccountInfo)
                .FirstOrDefaultAsync();

            return accountWithEmail?.AccountInfo;
        }

        public async Task<(bool, SyncKeycloakChangePasswordInfo?)> UpdatePassword(long accountId, string newPassword)
        {
            var account = await this.context.AccountInfos.FirstOrDefaultAsync(a => a.AccountInfoId == accountId);

            if (account == null)
            {
                return (false, null);
            }

            account.Password = PasswordHasher.GenerateIdentityV3Hash(newPassword);
            account.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            this.context.AccountInfos.Update(account);
            await this.context.SaveChangesAsync();

            // Build sync info for Keycloak
            var syncInfo = new SyncKeycloakChangePasswordInfo
            {
                AccountInfoId = accountId,
                Username = account.Username,
                NewPassword = newPassword
            };

            return (true, syncInfo);
        }

        public async Task<bool> VerifyPassword(long accountId, string password)
        {
            var account = await this.context.AccountInfos.FirstOrDefaultAsync(a => a.AccountInfoId == accountId);

            if (account == null)
            {
                return false;
            }

            return PasswordHasher.VerifyIdentityV3Hash(password, account.Password);
        }

        public async Task<(bool, SyncKeycloakChangePasswordInfo?)> ChangePassword(
            long accountId,
            string currentPassword,
            string newPassword)
        {
            var account = await this.context.AccountInfos.FirstOrDefaultAsync(a => a.AccountInfoId == accountId);

            if (account == null)
            {
                return (false, null);
            }

            // Verify current password
            if (!PasswordHasher.VerifyIdentityV3Hash(currentPassword, account.Password))
            {
                return (false, null);
            }

            // Update to new password
            account.Password = PasswordHasher.GenerateIdentityV3Hash(newPassword);
            account.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            this.context.AccountInfos.Update(account);
            await this.context.SaveChangesAsync();

            // Build sync info for Keycloak
            var syncInfo = new SyncKeycloakChangePasswordInfo
            {
                AccountInfoId = accountId,
                Username = account.Username,
                NewPassword = newPassword
            };

            return (true, syncInfo);
        }
    }
}
