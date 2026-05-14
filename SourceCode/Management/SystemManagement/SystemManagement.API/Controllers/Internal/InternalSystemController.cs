using Common.Core.APIResponse;
using Microsoft.AspNetCore.Mvc;
using SystemManagement.API.APIHandler;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.Controllers.Internal
{
    /// <summary>
    /// Internal APIs for system management (service-to-service communication)
    /// </summary>
    [Route("api/internal/[controller]")]
    [ApiController]
    public class InternalSystemController : ControllerBase
    {
        private readonly ISystemAPIHandler _apiHandler;

        public InternalSystemController(ISystemAPIHandler apiHandler)
        {
            _apiHandler = apiHandler;
        }

        /// <summary>
        /// Get all system infos with Redis cache
        /// </summary>
        [HttpGet("GetAllSystemInfos")]
        public async Task<ApiResponse<List<SystemInfo>>> GetAllSystemInfos()
        {
            return await _apiHandler.GetAllSystemInfos();
        }
    }
}
