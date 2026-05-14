using AccountManagement.API.AccountAPIHandler;
using AccountManagement.Domains.Privilege.Function;
using Common.Core.APIResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrivilegeController : ControllerBase
    {
        private readonly IPrivilegeAPIHandler _apiHandler;

        public PrivilegeController(IPrivilegeAPIHandler apiHandler) { this._apiHandler = apiHandler; }

        [HttpGet("GetFunctionsForAccount/{accountId}")]
        public async Task<ApiResponse<List<SystemGroupFunction>>> GetFunctionsForAccount(long accountId)
        { return await _apiHandler.GetFunctionsForAccount(accountId); }

        [AllowAnonymous]
        [HttpGet("GetFunctionsForSystem/{systemId}")]
        public async Task<ApiResponse<List<SystemGroupFunction>>> GetFunctionsForSystem(long systemId)
        { return await _apiHandler.GetFunctionsForSystem(systemId); }
    }
}
