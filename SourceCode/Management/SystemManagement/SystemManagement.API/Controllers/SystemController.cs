using AppSetting;
using Common.Core.APIResponse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SystemManagement.API.APIHandler;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private ISystemAPIHandler _apiHandler;
        private readonly AppConfig _appConfig;

        public SystemController(ISystemAPIHandler apiHandler,
            IOptionsSnapshot<AppConfig> appConfig)
        {
            _apiHandler = apiHandler;
            _appConfig = appConfig.Value;
        }

        [Route("{systemId}")]
        [HttpGet]
        public async Task<ApiResponse<SystemInfo>> GetSystemById([FromRoute] long systemId)
        {
            return await _apiHandler.GetSystemInformation(systemId);
        }

        [Route("getkeycloak/{systemId}")]
        [HttpGet]
        public async Task<ApiResponse<KeycloakAuthResponse>> GetKeycloakSetting([FromRoute] long systemId)
        {
            var system = await _apiHandler.GetSystemInformation(systemId);

            var response = new KeycloakAuthResponse
            {
                Realm = system.Data?.GetInfoExtraByKey(eSystemInformationKey.Realm) ?? string.Empty,
                ServerUrl = _appConfig.KeyCloak.ServerUrl,
                Audience = _appConfig.KeyCloak.Audience
            };

            return response;
        }
    }
}
