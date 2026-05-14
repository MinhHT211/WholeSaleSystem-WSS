//-----------------------------------------------------------------------
// <copyright file="AuthenticationRepository.cs" company="Vietnam Informatics Technology Solution Joint Stock Company">
//     Namespace : AccountManagement.DataAccess.Repositories.Auth
//     Class     : AuthenticationRepository
//     Author    : Ha Hieu
//     Date      : 30/03/2026 01:39:19
//     Copyright (c) Vietnam Informatics Technology Solution Joint Stock Company. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using AccountManagement.DataAccess.DataLayer;
using AccountManagement.DataAccess.Repositories.Privilege;
using AccountManagement.DataAccess.Utilities.Security;
using AccountManagement.Domains.Auth;
using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using AppSetting;
using Common.Core.APIResponse;
using Common.Core.Repositories;
using Common.Core.Utilities.Default;
using Common.Core.Utilities.Helper;
using Common.Core.Utilities.Identity;
using Common.Core.Utilities.Security;
using Core.EnumModels;
using Core.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AccountManagement.DataAccess.Repositories.Auth
{
    /**
     * IAuthenticationRepository
     */
    public interface IAuthenticationRepository : IBaseRepository<AccountInfo, AccountManagementContext>
    {
        #region "Authentication methods"
        Task<StatusResult<AccountToken>> Login(long systemId, string hardwareInfo, string accountname, string password);

        Task<StatusResult<AccountToken>> LoginByToken(long systemId, string hardwareInfo, string accessToken, string refreshToken);

        Task<StatusResult<bool>> ChangePassword(long accountID, string oldPassword, string newPassword);

        Task<StatusResult<AccountToken>> RefreshToken(long systemId, string hardwareInfo, string token, string refreshToken);

        Task<StatusResult<bool>> RevokeToken(string hardwareInfo, string token, string refreshToken);

        Task<StatusResult<bool>> RevokeAllTokens(string hardwareInfo, string token);
        #endregion
    }

    /**
     * AuthenticationRepository
     */
    public class AuthenticationRepository : BaseRepository<AccountInfo, AccountManagementContext>, IAuthenticationRepository
    {
        PrivilegeRepository? privilegeRepository;

        public AuthenticationRepository(AccountManagementContext context, PrivilegeRepository? privilegeRepository) : base(
            context)
        { this.privilegeRepository = privilegeRepository ?? new PrivilegeRepository(context); }

        #region "Validate methods"
        public Enum ValidateAccountAccess(long systemId, AccountInfo account)
        {
            var groupIds = new List<long>();

            foreach (var r in account.AccountRelationships)
            {
                groupIds.Add(r.AccountGroupInfoId);
            }

            var groups = this.context.AccountGroupInfos
                .Where(g => groupIds.Contains(g.AccountGroupInfoId))
                .Include(g => g.AccountGroupInfoExtras)
                .ToList();

            if (groups.Count == 0)
            {
                return eAccountErrorCode.SystemAccessDeny;
            }

            foreach (var group in groups)
            {
                var accesses = group.GetInformationValueOrDefaultByKey(eAccountGroupInformationKey.SystemAccess);
                if (accesses == string.Empty)
                {
                    continue;
                }

                var systems = accesses.Split(SymbolDefault.SymbolSplitArray);
                if (systems.Contains(systemId.ToString()) ||
                    systems.Contains((AppSettingConstants.SystemDefault).ToString()))
                {
                    return GeneralCode.Success;
                }
            }

            return eAccountErrorCode.SystemAccessDeny;
        }

        public Enum ValidateActiveAccount(AccountInfo account)
        {
            if (!account.Active)
            {
                return eAccountErrorCode.AccountInactive;
            }

            return GeneralCode.Success;
        }

        public Enum ValidateNumberLoginAttempt(AccountInfo account)
        {
            var number_login_failed_string = account.GetInformationValueOrDefaultByKey(
                eAccountInformationKey.NumberLoginAttempt);

            var limitFailureLoginTimes =
                account.AccountRelationships
                .Select(
                    ar => ar.AccountGroupInfo?.GetIntValueOrDefaultByKey(
                        eAccountGroupInformationKey.LimitFailureLoginTime))
                .ToList();

            var limitFailureLoginTime = limitFailureLoginTimes.Contains(0) ? 0 : limitFailureLoginTimes.Max();

            var number_login_failed = number_login_failed_string == string.Empty
                ? 0
                : int.Parse(number_login_failed_string);

            if (limitFailureLoginTime > 0 && number_login_failed >= limitFailureLoginTime)
            {
                return eAccountErrorCode.AccountLocked;
            }

            return GeneralCode.Success;
        }

        public Enum ValidatePasswordCorrect(string password, AccountInfo account)
        {
            // Check password is incorrect or not
            if (!PasswordHasher.VerifyIdentityV3Hash(password, account.Password))
            {
                var number_login_failed = context.AccountInfoExtras
                    .SingleOrDefault(
                        s => s.AccountInfoId == account.AccountInfoId &&
                            s.InfoExtraKey == eAccountInformationKey.NumberLoginAttempt.ToString());

                if (number_login_failed == null)
                {
                    var new_token_setting = new AccountInfoExtra
                    {
                        AccountInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                account.AccountInfoId,
                                (int)eAccountInformationKey.NumberLoginAttempt),
                        AccountInfoId = account.AccountInfoId,
                        InfoExtraKey = eAccountInformationKey.NumberLoginAttempt.ToString(),
                        InfoExtraValue = 1.ToString()
                    };
                    context.AccountInfoExtras.Add(new_token_setting);
                }
                else
                {
                    number_login_failed.InfoExtraValue =
                        (int.Parse(number_login_failed.InfoExtraValue) + 1).ToString();
                }
                context.SaveChanges();

                return eAccountErrorCode.PasswordNotMatch;
            }

            return GeneralCode.Success;
        }

        public Enum ValidateTokenCorrect(string hardwareInfo, string refreshToken, AccountInfo account)
        {
            var existRefreshToken = context.RefreshTokens
                .SingleOrDefault(s => s.AccountInfoId == account.AccountInfoId && s.HardwareInfo == hardwareInfo);

            if (existRefreshToken == null ||
                existRefreshToken.Token != refreshToken ||
                existRefreshToken.ExpiredTime < DateTime.Now)
            {
                return eAccountErrorCode.AccessTokenInvalid;
            }

            return GeneralCode.Success;
        }
        #endregion

        #region "Update information private functions"
        /// <summary>
        ///
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        private void updateLoginTime(AccountInfo account)
        {
            // Update last login time
            var last_login_time_setting = context.AccountInfoExtras
                .SingleOrDefault(
                    s => s.AccountInfoId == account.AccountInfoId &&
                        s.InfoExtraKey == eAccountInformationKey.LastLoginTime.ToString());
            if (last_login_time_setting == null)
            {
                var new_last_login_time_setting = new AccountInfoExtra
                {
                    AccountInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            account.AccountInfoId,
                            (int)eAccountInformationKey.LastLoginTime),
                    AccountInfoId = account.AccountInfoId,
                    InfoExtraKey = eAccountInformationKey.LastLoginTime.ToString(),
                    InfoExtraValue = DateTime.Now.ToString(DateTimeHelper.DateTimeFormatString)
                };
                context.AccountInfoExtras.Add(new_last_login_time_setting);
            }
            else
            {
                last_login_time_setting.InfoExtraValue = DateTime.Now.ToString(DateTimeHelper.DateTimeFormatString);
            }

            // Reset number of login attempt
            var number_login_attempt_setting = context.AccountInfoExtras
                .SingleOrDefault(
                    s => s.AccountInfoId == account.AccountInfoId &&
                        s.InfoExtraKey == eAccountInformationKey.NumberLoginAttempt.ToString());

            if (number_login_attempt_setting == null)
            {
                var new_token_setting = new AccountInfoExtra
                {
                    AccountInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                            account.AccountInfoId,
                            (int)eAccountInformationKey.NumberLoginAttempt),
                    AccountInfoId = account.AccountInfoId,
                    InfoExtraKey = eAccountInformationKey.NumberLoginAttempt.ToString(),
                    InfoExtraValue = 0.ToString()
                };
                context.AccountInfoExtras.Add(new_token_setting);
            }
            else
            {
                number_login_attempt_setting.InfoExtraValue = 0.ToString();
            }
            context.SaveChanges();
        }
        #endregion

        #region "Get information private functions"
        /// <summary>
        /// Get account info by accountGUID
        /// </summary>
        /// <param name="accountname"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private StatusResult<AccountInfo> getAccountInfoByUsername(string username)
        {
            // Get account info by accountGUID
            var account = context.AccountInfos
                .Where(a => a.Username == username && a.Active && !a.Archive)
                .Include(a => a.AccountInfoExtras.Where(e => e.Active))
                .Include(a => a.AccountRelationships.Where(e => e.Active))
                .ThenInclude(ar => ar.AccountGroupInfo)
                .ThenInclude(ag => ag.AccountGroupInfoExtras.Where(agi => agi.Active))
                .FirstOrDefault();

            if (account == null)
            {
                return eAccountErrorCode.UserNameNotFound;
            }

            return account;
        }

        /// <summary>
        /// Get account info by token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="tokenService"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private StatusResult<AccountInfo> getAccountInfoByToken(string token)
        {
            var accountId = getAccountIDFromToken(token);

            var Account = context.AccountInfos
                .Where(a => a.AccountInfoId == accountId)
                .Include(a => a.AccountInfoExtras.Where(e => e.Active))
                .Include(a => a.AccountRelationships.Where(e => e.Active))
                .FirstOrDefault();
            if (Account == null)
            {
                return eAccountErrorCode.AccessTokenInvalid;
            }

            return Account;
        }

        /// <summary>
        /// Get account info by GUID
        /// </summary>
        /// <param name="accountGUID"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private StatusResult<AccountInfo> getAccountInfoByID(long accountId)
        {
            // Get account info by GUID
            var account = context.AccountInfos
                .Where(a => a.AccountInfoId == accountId)
                .Include(a => a.AccountInfoExtras.Where(e => e.Active))
                .Include(a => a.AccountRelationships.Where(e => e.Active))
                .FirstOrDefault();

            if (account == null)
            {
                return eAccountErrorCode.AccountNotFound;
            }

            return account;
        }

        /// <summary>
        /// Get account ID from token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="tokenService"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private long getAccountIDFromToken(string token)
        {
            // Get principal from token
            var principal = TokenGenerator.GetPrincipalFromToken(token);
            if (principal.Identity == null)
            {
                throw new ValidationException(string.Format("Can't get principal from token {0}", token));
            }

            // Get account GUID from principal
            var accountId = principal.Identity.Name;
            if (accountId == null)
            {
                throw new ValidationException(string.Format("Can't get account Id from token {0}", token));
            }

            return long.Parse(accountId);
        }
        #endregion

        #region "Token functions"
        private List<Claim> createAccountClaims(long systemId, AccountInfo account)
        {
            var accountsClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, account.AccountInfoId.ToString()),
                new Claim(ClaimTypes.System, systemId.ToString()),
                new Claim(ClaimTypes.PrimarySid, (account.AccountRelationships.FirstOrDefault()?.AccountGroupInfoId ?? 0).ToString())
            };

            if (this.privilegeRepository != null)
            {
                var accountGroupSystemRoles = this.privilegeRepository
                    .GetAccountGroupSystemRolesByAccountId(account.AccountInfoId)
                    .Result;
                //var accountGroupMapRoles = this.privilegeRepository
                //    .GetAccountGroupMapRolesByAccountId(account.AccountInfoId)
                //    .Result;

                var roles = new List<string>();

                //if(accountGroupMapRoles != null && accountGroupMapRoles.Count > 0)
                //{
                //    var mapRoles = accountGroupMapRoles.Select(x => x.Role).ToList();
                //    roles = mapRoles.Concat(roles).ToList();
                //}

                if (accountGroupSystemRoles != null && accountGroupSystemRoles.Count > 0)
                {
                    var systemRoles = accountGroupSystemRoles.Select(x => x.Role).ToList();
                    roles = systemRoles.Concat(roles).ToList();
                }

                if (roles.Count > 0)
                {
                    var rolesHash = StringCipher.EncryptString(
                        String.Join(SymbolDefault.SymbolSplitArray, roles.ToArray()));

                    accountsClaims.Add(new Claim(ClaimTypes.Role, rolesHash));
                }
            }

            return accountsClaims;
        }

        private AccountToken createAccountToken(long systemId, string hardwareInfo, AccountInfo account)
        {
            // Generate access token
            var accountsClaims = createAccountClaims(systemId, account);

            var accessToken = TokenGenerator.GenerateAccessToken(accountsClaims);
            var tokenExpiryDateTime = DateTime.Now.AddMinutes(AuthenticationManager.AccessTokenValidityInMinutes);
            var refreshToken = TokenGenerator.GenerateRefreshToken();
            var refreshTokenExpiryDateTime = DateTime.Now.AddDays(AuthenticationManager.RefreshTokenValidityInDays);

            // Write token
            var multipleAccessValue = account.GetInformationValueOrDefaultByKey(eAccountInformationKey.MultipleAccess);
            var multipleAccessFlag = multipleAccessValue == string.Empty ? false : bool.Parse(multipleAccessValue);

            if (!multipleAccessFlag)
            {
                context.RefreshTokens
                    .RemoveRange(context.RefreshTokens.Where(s => s.AccountInfoId == account.AccountInfoId).ToList());
                context.SaveChanges();
            }

            var existRefreshToken = context.RefreshTokens
                .SingleOrDefault(s => s.AccountInfoId == account.AccountInfoId && s.HardwareInfo == hardwareInfo);

            if (existRefreshToken == null)
            {
                var newRefreshToken = new RefreshToken
                {
                    AccountInfoId = account.AccountInfoId,
                    Token = refreshToken,
                    HardwareInfo = hardwareInfo,
                    ExpiredTime = refreshTokenExpiryDateTime
                };
                context.RefreshTokens.Add(newRefreshToken);
                context.SaveChanges();
            }
            else
            {
                existRefreshToken.Token = refreshToken;
                existRefreshToken.UpdatedAt = DateTime.Now;
                existRefreshToken.ExpiredTime = refreshTokenExpiryDateTime;

                context.SaveChanges();
            }

            return new AccountToken
            {
                AccountId = account.AccountInfoId,
                Username = account.Username,
                AccessToken = accessToken,
                TokenExpiredIn = (long)tokenExpiryDateTime.Subtract(DateTime.Now).TotalSeconds,
                RefreshToken = refreshToken,
                RefreshTokenExpiredIn = (long)refreshTokenExpiryDateTime.Subtract(DateTime.Now).TotalSeconds,
                FullName = account.GetInformationValueOrDefaultByKey(eAccountInformationKey.FullName),
            };
        }

        private AccountToken refreshAccessToken(long systemId, string hardwareInfo, AccountInfo account)
        {
            // Generate access token
            var accountsClaims = createAccountClaims(systemId, account);

            var accessToken = TokenGenerator.GenerateAccessToken(accountsClaims);
            var tokenExpiryDateTime = DateTime.Now.AddMinutes(AuthenticationManager.AccessTokenValidityInMinutes);

            return new AccountToken
            {
                AccountId = account.AccountInfoId,
                Username = account.Username,
                AccessToken = accessToken,
                TokenExpiredIn = (long)tokenExpiryDateTime.Subtract(DateTime.Now).TotalSeconds,
            };
        }
        #endregion

        #region "Authentication methods"
        /// <summary>
        /// Login method
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="hardwareInfo"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<StatusResult<AccountToken>> Login(long systemId, string hardwareInfo, string username, string password)
        {
            var account = getAccountInfoByUsername(username);
            if (!account.IsSuccess()) return account.Status;

            var status = ValidateActiveAccount(account);
            if (!status.IsSuccessCode()) return status;

            status = ValidateAccountAccess(systemId, account);
            if (!status.IsSuccessCode()) return status;

            status = ValidateNumberLoginAttempt(account);
            if (!status.IsSuccessCode()) return status;

            status = ValidatePasswordCorrect(password, account);
            if (!status.IsSuccessCode()) return status;

            updateLoginTime(account);

            return createAccountToken(systemId, hardwareInfo, account);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="hardwareInfo"></param>
        /// <param name="accessToken"></param>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<StatusResult<AccountToken>> LoginByToken(long systemId, string hardwareInfo, string accessToken, string refreshToken)
        {
            var account = getAccountInfoByToken(accessToken);
            if (!account.IsSuccess()) return account.Status;

            var status = ValidateActiveAccount(account);
            if (!status.IsSuccessCode()) return status;

            status = ValidateAccountAccess(systemId, account);
            if (!status.IsSuccessCode()) return status;

            status = ValidateNumberLoginAttempt(account);
            if (!status.IsSuccessCode()) return status;

            status = ValidateTokenCorrect(hardwareInfo, refreshToken, account);
            if (!status.IsSuccessCode()) return status;

            updateLoginTime(account);

            return createAccountToken(systemId, hardwareInfo, account);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="accountGUID"></param>
        /// <param name="oldPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public async Task<StatusResult<bool>> ChangePassword(long accountID, string oldPassword, string newPassword)
        {
            var account = getAccountInfoByID(accountID);
            if (account.IsSuccess()) return account.Status;

            var status = ValidateActiveAccount(account);
            if (!status.IsSuccessCode()) return status;

            status = ValidatePasswordCorrect(oldPassword, account);
            if (!status.IsSuccessCode()) return status;

            // Update new password
            account.Data.Password = PasswordHasher.GenerateIdentityV3Hash(newPassword);
            context.SaveChanges();

            return true;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="token"></param>
        /// <param name="refreshToken"></param>
        /// <param name="tokenService"></param>
        /// <returns></returns>
        public async Task<StatusResult<AccountToken>> RefreshToken(long systemId, string hardwareInfo, string token, string refreshToken)
        {
            var account = getAccountInfoByToken(token);
            if (account.IsSuccess()) return account.Status;

            var status = ValidateTokenCorrect(hardwareInfo, refreshToken, account);
            if (!status.IsSuccessCode()) return status;

            return refreshAccessToken(systemId, hardwareInfo, account);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="hardwareInfo"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<StatusResult<bool>> RevokeToken(string hardwareInfo, string token, string refreshToken)
        {
            var account = getAccountInfoByToken(token);
            if (account.IsSuccess()) return account.Status;

            var status = ValidateActiveAccount(account);
            if (!status.IsSuccessCode()) return status;

            var existRefreshToken = context.RefreshTokens
                .SingleOrDefault(
                    s => s.AccountInfoId == account.Data.AccountInfoId &&
                        s.HardwareInfo == hardwareInfo &&
                        s.Token == refreshToken);

            if (existRefreshToken != null)
            {
                context.RefreshTokens.Remove(existRefreshToken);
                context.SaveChanges();
                return true;
            }

            return false;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="hardwareInfo"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<StatusResult<bool>> RevokeAllTokens(string hardwareInfo, string token)
        {
            var account = getAccountInfoByToken(token);
            if (account.IsSuccess()) return account.Status;

            var status = ValidateActiveAccount(account);
            if (!status.IsSuccessCode()) return status;

            var existRefreshTokens = context.RefreshTokens.Where(s => s.AccountInfoId == account.Data.AccountInfoId).ToList();

            if (existRefreshTokens.Count() > 0)
            {
                context.RefreshTokens.RemoveRange(existRefreshTokens);
                context.SaveChanges();
                return true;
            }

            return false;
        }
        #endregion
    }
}
