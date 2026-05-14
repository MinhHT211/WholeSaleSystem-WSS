using Common.Core.APIResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SystemManagement.API.APIHandler;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VersionInfoController : ControllerBase
    {
        private readonly IVersionInfoAPIHandler _apiHandler;

        public VersionInfoController(IVersionInfoAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpGet("GetAllVersionInfos")]
        public async Task<ApiResponse<List<VersionInfo>>> GetAllVersionInfos()
        { return await _apiHandler.GetAllVersionInfos(); }

        [HttpGet("GetVersionInfoById")]
        public async Task<ApiResponse<VersionInfo?>> GetVersionInfoById([FromQuery] long versionInfoId)
        { return await _apiHandler.GetVersionInfoById(versionInfoId); }

        [HttpPost("AddVersionInfo")]
        public async Task<ApiResponse<VersionInfo>> AddVersionInfo([FromBody] VersionInfo input)
        { return await _apiHandler.AddVersionInfo(input); }

        [HttpPut("UpdateVersionInfo")]
        public async Task<ApiResponse<VersionInfo>> UpdateVersionInfo([FromBody] VersionInfo input)
        { return await _apiHandler.UpdateVersionInfo(input); }
    }
}