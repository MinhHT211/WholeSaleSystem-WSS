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
    public class AccountGroupController : ControllerBase
    {
        private readonly IAccountGroupAPIHandler _apiHandler;

        public AccountGroupController(IAccountGroupAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpGet("GetAllAccountGroupInfo")]
        public async Task<ApiResponse<List<AccountGroupInfo>>> GetAllAccountGroups()
        { return await _apiHandler.GetAllAccountGroups(); }

        [HttpPost("AddOrUpdateAccountGroup")]
        [DefinedErrorCode(AccountGroupCodeRequired, AccountGroupNameRequired, AccountGroupCodeDuplicated)]
        public async Task<ApiResponse<AccountGroupInfo>> AddOrUpdateAccountGroup(
            [FromBody] AccountGroupInfo accountGroup)
        { return await _apiHandler.AddOrUpdateAccountGroup(accountGroup); }

        [HttpDelete("RemoveAccountGroup")]
        [DefinedErrorCode(AccountGroupNotFound)]
        public async Task<ApiResponse<bool>> RemoveAccountGroup([FromQuery] long id)
        { return await _apiHandler.RemoveAccountGroup(id); }

        [HttpGet("GetAccountGroupInfoById")]
        [DefinedErrorCode(AccountGroupNotFound)]
        public async Task<ApiResponse<AccountGroupInfo?>> GetById([FromQuery] long id)
        { return await _apiHandler.GetAccountGroupById(id); }
    }
}
