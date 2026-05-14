using Common.Core.APIResponse;
using Microsoft.AspNetCore.Mvc;
using SystemManagement.API.APIHandler;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemSettingController : ControllerBase
    {
        private readonly ISystemSettingAPIHandler _apiHandler;

        public SystemSettingController(ISystemSettingAPIHandler apiHandler) { _apiHandler = apiHandler; }

        [HttpGet("GetAllSystemSettings")]
        public async Task<ApiResponse<List<SystemSetting>>> GetAllSystemSettings()
        { return await _apiHandler.GetAllSystemSettings(); }


        [HttpGet("GetSystemSettingByKey")]
        public async Task<ApiResponse<SystemSetting>> GetSystemSettingByKey([FromQuery] eSystemConfigKey key)
        { return await _apiHandler.GetSystemSettingByKey(key); }

        [HttpPut("UpdateSystemSetting")]
        public async Task<ApiResponse<SystemSetting>> UpdateSystemSetting([FromBody] SystemSetting input)
        { return await _apiHandler.UpdateSystemSetting(input); }
    }
}