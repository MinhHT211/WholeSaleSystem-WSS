using AccountManagement.API.AccountAPIHandler;
using AccountManagement.Domains.Individual;
using Common.Core.APIResponse;
using Core.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountAPIHandler _apiHandler;

        public AccountController(IAccountAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpGet("GetAllAccountInfo")]
        public async Task<ApiResponse<List<AccountInfo>>> GetAllAccounts()
        { return await _apiHandler.GetAllAccounts(); }

        [HttpPost("AddOrUpdateAccount")]
        [DefinedErrorCode(AccountUsernameRequired, AccountPasswordRequired, UsernameDuplicated)]
        public async Task<ApiResponse<AccountInfo>> AddOrUpdateAccount([FromBody] AccountInfo account)
        { return await _apiHandler.AddOrUpdateAccount(account); }

        [HttpDelete("RemoveAccount")]
        [DefinedErrorCode(AccountNotFound)]
        public async Task<ApiResponse<bool>> RemoveAccount([FromQuery] long id)
        { return await _apiHandler.RemoveAccount(id); }

        [HttpGet("GetAccountInfoById")]
        [DefinedErrorCode(AccountNotFound)]
        public async Task<ApiResponse<AccountInfo?>> GetById([FromQuery] long id)
        { return await _apiHandler.GetAccountById(id); }

        [AllowAnonymous]
        [HttpPost("ForgotPassword/SendCode")]
        [DefinedErrorCode(EmailRequired, EmailNotFound, FailedToSendEmail)]
        public async Task<ApiResponse<bool>> SendForgotPasswordCode([FromBody] ForgotPasswordRequest request)
        { return await _apiHandler.SendForgotPasswordCode(request.Email); }

        [AllowAnonymous]
        [HttpPost("ForgotPassword/ResetPassword")]
        [DefinedErrorCode(
            EmailRequired,
            VerificationCodeRequired,
            NewPasswordRequired,
            InvalidVerificationCode,
            AccountNotFound)]
        public async Task<ApiResponse<bool>> ResetPassword([FromBody] ResetPasswordRequest request)
        { return await _apiHandler.VerifyCodeAndResetPassword(request.Email, request.Code, request.NewPassword); }

        [HttpPost("ChangePassword")]
        [DefinedErrorCode(CurrentPasswordRequired, NewPasswordRequired, AccountNotFound, CurrentPasswordIncorrect)]
        public async Task<ApiResponse<bool>> ChangePassword([FromBody] ChangePasswordRequest request)
        { return await _apiHandler.ChangePassword(request.AccountId, request.CurrentPassword, request.NewPassword); }
    }
}
