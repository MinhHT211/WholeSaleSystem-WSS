using AccountManagement.API.AccountAPIHandler;
using AccountManagement.Domains.Individual;
using Common.Core.APIResponse;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.API.Controllers.Internal
{
    [Route("api/internal/[controller]")]
    [ApiController]
    public class InternalAccountGroupController : ControllerBase
    {
        private readonly IAccountGroupAPIHandler _apiHandler;

        public InternalAccountGroupController(IAccountGroupAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpGet("GetAllAccountGroups")]
        public async Task<ApiResponse<List<AccountGroupInfo>>> GetAllAccountGroups()
        { return await _apiHandler.GetAllAccountGroups(); }

        [HttpGet("GetAllAccountGroupById/{id}")]
        public async Task<ApiResponse<AccountGroupInfo?>> GetAllAccountGroupById([FromRoute] long id)
        { return await _apiHandler.GetAccountGroupById(id); }
    }
}