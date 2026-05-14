namespace Core.Extensions
{
    public static class AuthenticationExtension
    {
        public static WebApplicationBuilder AddCustomAuthentication(this WebApplicationBuilder builder)
        {
            var keycloakServerUrl = builder.Configuration["KeyCloak:ServerUrl"]?.TrimEnd('/');
            var audience = builder.Configuration["KeyCloak:Audience"] ?? "leus-api";
            var requireHttpsMetadata = builder.Configuration.GetValue<bool>("KeyCloak:RequireHttpsMetadata", false);
            var bypassSslValidation = builder.Configuration.GetValue<bool>("KeyCloak:BypassSslValidation", false);

            // Add services to the container.
            builder.Services
                .AddAuthentication(
                    options =>
                    {
                        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    })
                .AddJwtBearer(
                    options =>
                    {
                        // Don't set Authority statically - resolve dynamically from token's iss claim
                        options.Audience = audience;
                        options.RequireHttpsMetadata = requireHttpsMetadata;
                        options.SaveToken = true;

                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateIssuerSigningKey = true,
                            NameClaimType = "preferred_username",
                            RoleClaimType = "roles",
                            // Custom issuer validator - validate issuer domain matches KeyCloak:ServerUrl
                            IssuerValidator = (issuer, token, parameters) =>
                            {
                                if (!string.IsNullOrEmpty(keycloakServerUrl) &&
                                    issuer.StartsWith($"{keycloakServerUrl}/realms/", StringComparison.OrdinalIgnoreCase))
                                {
                                    return issuer;
                                }
                                throw new SecurityTokenInvalidIssuerException($"Invalid issuer: {issuer}. Expected domain: {keycloakServerUrl}");
                            }
                        };

                        options.Events = new JwtBearerEvents
                        {
                            // Dynamically resolve JWKS from token's iss claim
                            OnMessageReceived = async context =>
                            {
                                var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").LastOrDefault();
                                if (string.IsNullOrEmpty(token))
                                    return;

                                try
                                {
                                    // Decode token to get issuer
                                    var handler = new JwtSecurityTokenHandler();
                                    var jwtToken = handler.ReadJwtToken(token);
                                    var issuer = jwtToken.Issuer;

                                    if (!string.IsNullOrEmpty(issuer))
                                    {
                                        // Dynamically fetch JWKS from the issuer's well-known endpoint
                                        var metadataAddress = $"{issuer}/.well-known/openid-configuration";
                                        // Create HttpDocumentRetriever with optional SSL bypass for development
                                        HttpDocumentRetriever documentRetriever;
                                        if (bypassSslValidation)
                                        {
                                            var httpClientHandler = new HttpClientHandler
                                            {
                                                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                                            };
                                            var httpClient = new HttpClient(httpClientHandler);
                                            documentRetriever = new HttpDocumentRetriever(httpClient) { RequireHttps = requireHttpsMetadata };
                                        }
                                        else
                                        {
                                            documentRetriever = new HttpDocumentRetriever { RequireHttps = requireHttpsMetadata };
                                        }

                                        var configManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                                            metadataAddress,
                                            new OpenIdConnectConfigurationRetriever(),
                                            documentRetriever);

                                        var config = await configManager.GetConfigurationAsync(context.HttpContext.RequestAborted);
                                        context.Options.TokenValidationParameters.IssuerSigningKeys = config.SigningKeys;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    var logger = context.HttpContext.RequestServices.GetService<ILogger<JwtBearerEvents>>();
                                    logger?.LogError(ex, "Error resolving JWKS from token issuer");
                                }
                            },

                            OnTokenValidated = context =>
                            {
                                var identity = context.Principal?.Identity as ClaimsIdentity;
                                if (identity == null) return Task.CompletedTask;

                                // Extract realm from issuer and add as claim
                                var issuer = context.Principal?.FindFirst("iss")?.Value;
                                if (!string.IsNullOrEmpty(issuer))
                                {
                                    var realmMatch = System.Text.RegularExpressions.Regex.Match(issuer, @"/realms/([^/]+)$");
                                    if (realmMatch.Success)
                                    {
                                        identity.AddClaim(new Claim("realm", realmMatch.Groups[1].Value));
                                    }
                                }

                                // Extract realm_access.roles from token
                                var realmAccessClaim = context.Principal?.FindFirst("realm_access");
                                if (realmAccessClaim != null)
                                {
                                    try
                                    {
                                        var realmAccess = JObject.Parse(realmAccessClaim.Value);
                                        if (realmAccess.TryGetValue("roles", out var rolesToken) && rolesToken is JArray rolesArray)
                                        {
                                            foreach (var role in rolesArray)
                                            {
                                                identity.AddClaim(new Claim(identity.RoleClaimType, role.ToString()));
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        // Ignore parsing errors
                                    }
                                }

                                // Extract resource_access.{audience}.roles from token
                                var resourceAccessClaim = context.Principal?.FindFirst("resource_access");
                                if (resourceAccessClaim != null)
                                {
                                    try
                                    {
                                        var resourceAccess = JObject.Parse(resourceAccessClaim.Value);
                                        var tokenAudience = context.Options.Audience ?? "leus-api";
                                        if (resourceAccess.TryGetValue(tokenAudience, out var clientAccessToken) && clientAccessToken is JObject clientAccess)
                                        {
                                            if (clientAccess.TryGetValue("roles", out var rolesToken) && rolesToken is JArray rolesArray)
                                            {
                                                foreach (var role in rolesArray)
                                                {
                                                    identity.AddClaim(new Claim(identity.RoleClaimType, role.ToString()));
                                                }
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        // Ignore parsing errors
                                    }
                                }

                                return Task.CompletedTask;
                            }
                        };
                    });

            builder.Services.AddAuthorization(options =>
            {
                // Policy based on roles from Keycloak
                options.AddPolicy("RequireAdmin", policy => policy.RequireRole("admin"));
                options.AddPolicy("RequireManager", policy => policy.RequireRole("manager"));
                options.AddPolicy("RequireUser", policy => policy.RequireRole("user"));
            });

            builder.Services.AddMemoryCache();
            builder.Services
                .AddOutputCache(
                    options =>
                    {
                        options.AddBasePolicy(b => b.Cache());
                    });

            builder.Services.AddHttpContextAccessor();

            builder.Services
                .AddCors(
                    options =>
                    {
                        options.AddPolicy(
                            "WSSPolicy",
                            b => b
                                .AllowAnyOrigin()
                                .AllowAnyMethod()
                                .AllowAnyHeader());
                        options.AddPolicy(
                            "WSSSignalRPolicy",
                            b => b
                                .AllowAnyMethod()
                                .AllowAnyHeader()
                                .AllowCredentials()
                                .SetIsOriginAllowed((hosts) => true));
                    });

            return builder;
        }
    }
}
