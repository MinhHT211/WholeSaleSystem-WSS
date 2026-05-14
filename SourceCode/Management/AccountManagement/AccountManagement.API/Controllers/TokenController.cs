using AccountManagement.API.AccountAPIHandler;
using AccountManagement.Domains.Keycloak;
using Common.Core.APIResponse;
using Core.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ITokenAPIHandler _apiHandler;

        public TokenController(ITokenAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpPost("Login")]
        [DefinedErrorCode(UserNameNotFound, PasswordNotMatch, AccountLocked, AccountInactive)]
        public async Task<ApiResponse<KeycloakTokenResponse>> Login([FromBody] LoginRequest request)
        { return await _apiHandler.Login(request.Username, request.Password); }

        [HttpPost("Refresh")]
        [DefinedErrorCode(AccessTokenInvalid)]
        public async Task<ApiResponse<KeycloakTokenResponse>> Refresh([FromBody] RefreshTokenRequest request)
        { return await _apiHandler.RefreshToken(request.RefreshToken); }
    }
}