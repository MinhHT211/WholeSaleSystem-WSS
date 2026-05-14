using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Keycloak;
using AppSetting.Models;
using Common.Core.APIResponse;
using Core.EnumModels;
using Microsoft.Extensions.Options;
using RedisCache;
using System.Text.Json;

namespace AccountManagement.API.AccountAPIHandler
{
    public interface ITokenAPIHandler
    {
        Task<StatusResult<KeycloakTokenResponse>> Login(string username, string password);
        Task<StatusResult<KeycloakTokenResponse>> RefreshToken(string refreshToken);
    }

    public class TokenAPIHandler : ITokenAPIHandler
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<TokenAPIHandler> _logger;
        private readonly KeyCloakSetting _keycloakSetting;
        private readonly AppConfig _appConfig;
        private readonly IRedisCacheService _redisCache;

        public TokenAPIHandler(
            IHttpClientFactory httpClientFactory,
            ILogger<TokenAPIHandler> logger,
            IOptionsSnapshot<AppConfig> appConfig,
            IRedisCacheService redisCache)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _keycloakSetting = appConfig.Value?.KeyCloak ?? throw new ArgumentNullException(nameof(appConfig));
            _appConfig = appConfig.Value;
            _redisCache = redisCache;
        }

        public async Task<StatusResult<KeycloakTokenResponse>> Login(string username, string password)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(LeusHTTPClientName.Keycloak);
                var tokenEndpoint = $"/realms/{_appConfig.KeycloakDefaultRealm}/protocol/openid-connect/token";

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "password"),
                    new KeyValuePair<string, string>("client_id", _keycloakSetting.Audience),
                    new KeyValuePair<string, string>("username", username),
                    new KeyValuePair<string, string>("password", password)
                });

                var response = await client.PostAsync(tokenEndpoint, content);
                var raw = await response.Content.ReadAsStringAsync();

                _logger.LogInformation(
                    "[{Handler}] Login realm={Realm} status={Status}",
                    nameof(TokenAPIHandler), _appConfig.KeycloakDefaultRealm, response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    var error = JsonSerializer.Deserialize<KeycloakErrorResponse>(raw);
                    var code = MapLoginError(error?.Error, error?.ErrorDescription);
                    return StatusResult<KeycloakTokenResponse>.Generate(code);
                }

                var tokenResponse = JsonSerializer.Deserialize<KeycloakTokenResponse>(raw);
                return StatusResult<KeycloakTokenResponse>.Generate(tokenResponse!, GeneralCode.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{Handler}] Login exception", nameof(TokenAPIHandler));
                return GeneralCode.NotSuccess;
            }
        }

        public async Task<StatusResult<KeycloakTokenResponse>> RefreshToken(string refreshToken)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(LeusHTTPClientName.Keycloak);
                var tokenEndpoint = $"/realms/{_appConfig.KeycloakDefaultRealm}/protocol/openid-connect/token";

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("client_id", _keycloakSetting.Audience),
                    new KeyValuePair<string, string>("refresh_token", refreshToken)
                });

                var response = await client.PostAsync(tokenEndpoint, content);
                var raw = await response.Content.ReadAsStringAsync();

                _logger.LogInformation(
                    "[{Handler}] RefreshToken realm={Realm} status={Status}",
                    nameof(TokenAPIHandler), _appConfig.KeycloakDefaultRealm, response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusResult<KeycloakTokenResponse>.Generate(eAccountErrorCode.AccessTokenInvalid);
                }

                var tokenResponse = JsonSerializer.Deserialize<KeycloakTokenResponse>(raw);
                return StatusResult<KeycloakTokenResponse>.Generate(tokenResponse!, GeneralCode.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{Handler}] RefreshToken exception", nameof(TokenAPIHandler));
                return GeneralCode.NotSuccess;
            }
        }

        private static eAccountErrorCode MapLoginError(string? error, string? description)
        {
            if (error == "invalid_grant")
            {
                var desc = description?.ToLowerInvariant() ?? string.Empty;
                if (desc.Contains("locked")) return eAccountErrorCode.AccountLocked;
                if (desc.Contains("disabled") || desc.Contains("inactive")) return eAccountErrorCode.AccountInactive;
                return eAccountErrorCode.UserNameNotFound;
            }
            return eAccountErrorCode.UserNameNotFound;
        }
    }
}