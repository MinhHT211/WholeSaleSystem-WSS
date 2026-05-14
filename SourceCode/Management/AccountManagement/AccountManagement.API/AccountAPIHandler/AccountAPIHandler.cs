using AccountManagement.DataAccess.Repositories.UnitOfWork;
using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using Common.Core.APIResponse;
using Common.Core.Utilities.EmailSender;
using Core.EnumModels;
using MassTransitPublisher.Publishers;
using MassTransitPublisher.TransitModels.SyncKeycloak;
using Microsoft.Extensions.Options;
using RedisCache;

namespace AccountManagement.API.AccountAPIHandler
{
    public interface IAccountAPIHandler
{
    Task<StatusResult<List<AccountInfo>>> GetAllAccounts();

    Task<StatusResult<AccountInfo>> AddOrUpdateAccount(AccountInfo account);

        Task<StatusResult<bool>> RemoveAccount(long accountInfoId);

    Task<StatusResult<AccountInfo?>> GetAccountById(long accountInfoId);

    Task<StatusResult<bool>> SendForgotPasswordCode(string email);

    Task<StatusResult<bool>> VerifyCodeAndResetPassword(string email, string code, string newPassword);

    Task<StatusResult<bool>> ChangePassword(long accountId, string currentPassword, string newPassword);
}

public class AccountAPIHandler : IAccountAPIHandler
{
    private const string DefaultSyncKeycloakQueueEndpoint = "sync-keycloak-info";
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AccountAPIHandler> _logger;
    private readonly EmailSenderConfiguration _emailConfig;
    private readonly AccountServiceConfig _accountServiceConfig;
    private readonly IBus _bus;
    private readonly IRedisCacheService _redisCache;
    private readonly string _syncQueueEndpoint;


        public AccountAPIHandler(
        ILogger<AccountAPIHandler> logger,
        IServiceScopeFactory scopeFactory,
        EmailSenderConfiguration emailConfig,
        IOptionsSnapshot<AccountServiceConfig> accountServiceConfig,
        IBus bus,
        IRedisCacheService redisCache)
    {
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        this._emailConfig = emailConfig ?? throw new ArgumentNullException(nameof(emailConfig));
        this._accountServiceConfig = accountServiceConfig?.Value ??
            throw new ArgumentNullException(nameof(accountServiceConfig));
        _bus = bus;
        _redisCache = redisCache;
        _syncQueueEndpoint = string.IsNullOrWhiteSpace(_accountServiceConfig?.RabbitMQEndpoints?.SyncKeycloakInfo_Endpoint)
            ? DefaultSyncKeycloakQueueEndpoint
            : _accountServiceConfig.RabbitMQEndpoints.SyncKeycloakInfo_Endpoint;
        }

    public async Task<StatusResult<List<AccountInfo>>> GetAllAccounts()
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
            var data = await uow.AccountRepository.GetAccountInfos();
            return data;
        }
    }

    public async Task<StatusResult<AccountInfo>> AddOrUpdateAccount(AccountInfo account)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            try
            {
                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                var status = await ValidateAccount(uow, account);

                if (!status.IsSuccessCode())
                {
                    return status;
                }

                var (accountInfo, syncInfo) = await uow.AccountRepository.AddOrUpdateAccount(account);

                if (accountInfo is null)
                {
                    return GeneralCode.NotSuccess;
                }

                // Publish to RabbitMQ for Keycloak sync
                var publishResult = await RabbitMQPublisher.SendMessage(
                    new SyncKeycloakInfo
                    {
                        SyncTypeId =
                            syncInfo.IsDeleted
                                    ? EnumSyncKeyCloakType.DeleteAccount
                                    : EnumSyncKeyCloakType.AddOrUpdateAccount,
                        SyncAccountInfo = syncInfo
                    },
                    _logger,
                    _bus,
                    _syncQueueEndpoint);

                if (!publishResult)
                {
                    _logger.LogWarning(
                        "Account {AccountInfoId} saved but Keycloak sync message publish failed. QueueEndpoint={QueueEndpoint}",
                        accountInfo.AccountInfoId,
                        _syncQueueEndpoint);
                }

                return accountInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while AddOrUpdate Account");
                return GeneralCode.InternalServerError;
            }
        }
    }

    public async Task<StatusResult<bool>> RemoveAccount(long accountInfoId)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            try
            {
                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                var (isRemoved, syncInfo) = await uow.AccountRepository.RemoveAccount(accountInfoId);

                if (!isRemoved || syncInfo is null)
                {
                    return eAccountErrorCode.AccountNotFound;
                }

                await RabbitMQPublisher.SendMessage(
                    new SyncKeycloakInfo
                    {
                        SyncTypeId = EnumSyncKeyCloakType.DeleteAccount,
                        SyncAccountInfo = syncInfo,
                    },
                    _logger,
                    _bus,
                    _syncQueueEndpoint);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while Remove Account {AccountInfoId}", accountInfoId);
                return GeneralCode.InternalServerError;
            }
        }
    }

    public async Task<StatusResult<AccountInfo?>> GetAccountById(long accountInfoId)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            _logger.LogInformation("Get AccountInfo by id {AccountInfoId}", accountInfoId);
            try
            {
                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                var data = await uow.AccountRepository.GetAccountById(accountInfoId);

                if (data == null)
                {
                    return eAccountErrorCode.AccountNotFound;
                }

                _logger.LogInformation(
                    "Get AccountInfo by id {AccountInfoId} successfully - data: {AccountInfo}",
                    accountInfoId,
                    data.JsonSerialize());

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get AccountInfo by id {AccountInfoId} failed", accountInfoId);
                return GeneralCode.InternalServerError;
            }
        }
    }

    #region Private method
    private async Task<Enum> ValidateAccount(IAccountManagementUoW uow, AccountInfo account)
    {
        if (string.IsNullOrWhiteSpace(account.Username))
        {
            return eAccountErrorCode.AccountUsernameRequired;
        }

        if (string.IsNullOrWhiteSpace(account.Password))
        {
            return eAccountErrorCode.AccountPasswordRequired;
        }

        var existed = await uow.AccountRepository.GetAccountByUsername(account.Username);

        if (existed != null && existed.AccountInfoId != account.AccountInfoId)
        {
            return eAccountErrorCode.UsernameDuplicated;
        }

        var emailExtra = account.AccountInfoExtras
            ?.FirstOrDefault(e => e.InfoExtraKey == eAccountInformationKey.Email.ToString());

        if (!string.IsNullOrWhiteSpace(emailExtra?.InfoExtraValue))
        {
            var existedByEmail = await uow.AccountRepository.GetAccountByEmail(emailExtra.InfoExtraValue);

            if (existedByEmail != null && existedByEmail.AccountInfoId != account.AccountInfoId)
            {
                return eAccountErrorCode.EmailDuplicated;
            }
        }

        return GeneralCode.Success;
    }
    #endregion

    #region Forgot Password
    public async Task<StatusResult<bool>> SendForgotPasswordCode(string email)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return eAccountErrorCode.EmailRequired;
                }

                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                var account = await uow.AccountRepository.GetAccountByEmail(email);

                if (account == null)
                {
                    return eAccountErrorCode.EmailNotFound;
                }

                // Create verification code (expires in 5 minutes)
                var verificationCode = await uow.VerificationCodeRepository
                    .CreateVerificationCode(account.AccountInfoId, email, 5);

                // Send email
                string mailSubject = "[LEUS] Password Reset Verification Code";
                string message = $@"
                        Dear User,<br/><br/>
                        You have requested to reset your password.<br/>
                        Your verification code is: <strong>{verificationCode.Code}</strong><br/><br/>
                        This code will expire in 5 minutes.<br/><br/>
                        If you did not request this, please ignore this email.<br/><br/>
                        Best regards,<br/>
                        <strong>Vietnam Informatics Technology Solution</strong>";

                await EmailSenderHelper.SendEmailAsync(
                    mailSubject,
                    message,
                    new List<string> { email },
                    _emailConfig);

                _logger.LogInformation(
                    "Verification code sent to {Email} for AccountId {AccountId}",
                    email,
                    account.AccountInfoId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while sending forgot password code to {Email}", email);
                return eAccountErrorCode.FailedToSendEmail;
            }
        }
    }

    public async Task<StatusResult<bool>> VerifyCodeAndResetPassword(string email, string code, string newPassword)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return eAccountErrorCode.EmailRequired;
                }

                if (string.IsNullOrWhiteSpace(code))
                {
                    return eAccountErrorCode.VerificationCodeRequired;
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    return eAccountErrorCode.NewPasswordRequired;
                }

                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();

                // Verify the code
                var verificationCode = await uow.VerificationCodeRepository.GetValidVerificationCode(email, code);

                if (verificationCode == null)
                {
                    return eAccountErrorCode.InvalidVerificationCode;
                }

                // Update password
                var (success, syncInfo) = await uow.AccountRepository
                    .UpdatePassword(verificationCode.AccountInfoId, newPassword);

                if (!success)
                {
                    return eAccountErrorCode.AccountNotFound;
                }

                // Publish to RabbitMQ for Keycloak sync
                if (syncInfo != null)
                {
                    await RabbitMQPublisher.SendMessage(
                        new SyncKeycloakInfo
                        {
                            SyncTypeId = EnumSyncKeyCloakType.ChangePassword,
                            SyncChangePasswordInfo = syncInfo
                        },
                        _logger,
                        _bus,
                        _syncQueueEndpoint);
                }

                // Mark code as used
                await uow.VerificationCodeRepository.MarkCodeAsUsed(verificationCode.VerificationCodeId);

                _logger.LogInformation(
                    "Password reset successful for AccountId {AccountId}",
                    verificationCode.AccountInfoId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while verifying code and resetting password for {Email}", email);
                return GeneralCode.InternalServerError;
            }
        }
    }
    #endregion

    #region Change Password
    public async Task<StatusResult<bool>> ChangePassword(long accountId, string currentPassword, string newPassword)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentPassword))
                {
                    return eAccountErrorCode.CurrentPasswordRequired;
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    return eAccountErrorCode.NewPasswordRequired;
                }

                var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();

                // Get account
                var account = await uow.AccountRepository.GetAccountById(accountId);

                if (account == null)
                {
                    return eAccountErrorCode.AccountNotFound;
                }

                // Verify current password and update
                var (success, syncInfo) = await uow.AccountRepository
                    .ChangePassword(accountId, currentPassword, newPassword);

                if (!success)
                {
                    return eAccountErrorCode.CurrentPasswordIncorrect;
                }

                // Publish to RabbitMQ for Keycloak sync
                if (syncInfo != null)
                {
                    await RabbitMQPublisher.SendMessage(
                        new SyncKeycloakInfo
                        {
                            SyncTypeId = EnumSyncKeyCloakType.ChangePassword,
                            SyncChangePasswordInfo = syncInfo
                        },
                        _logger,
                        _bus,
                        _syncQueueEndpoint);
                }

                _logger.LogInformation("Password changed successfully for AccountId {AccountId}", accountId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while changing password for AccountId {AccountId}", accountId);
                return GeneralCode.InternalServerError;
            }
        }
    }
    #endregion
}
}