using Core.Filters;
using AppSetting;

namespace Core.Extensions
{
    public static class SwaggerExtension
    {
        public static WebApplicationBuilder AddCustomSwaggerGen(this WebApplicationBuilder builder, string? serviceName = null)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services
                .AddSwaggerGen(
                    setup =>
                    {
                        // Get service name from AppConfig if available
                        var config = builder.Configuration.Get<AppConfig>();
                        var title = !string.IsNullOrEmpty(serviceName) ? serviceName :
                                   (!string.IsNullOrEmpty(config?.ServiceName) ? config.ServiceName : "Leus Logistics API");

                        // Add Swagger document
                        setup.SwaggerDoc(
                            "v1",
                            new OpenApiInfo
                            {
                                Title = title,
                                Version = "v1",
                                Description = "API Documentation for Leus Logistics System"
                            });

                        // Include 'SecurityScheme' to use JWT Authentication
                        var jwtSecurityScheme = new OpenApiSecurityScheme
                        {
                            BearerFormat = "JWT",
                            Name = "JWT Authentication",
                            In = ParameterLocation.Header,
                            Type = SecuritySchemeType.Http,
                            Scheme = JwtBearerDefaults.AuthenticationScheme,
                            Description = "Put **_ONLY_** your JWT Bearer token on textbox below!",
                        };

                        setup.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, jwtSecurityScheme);
                        setup.AddSecurityRequirement(
                            openApiDoc => new OpenApiSecurityRequirement
                            {
                                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, openApiDoc, null)] =
                                    new List<string>()
                            });

                        setup.OperationFilter<DefinedErrorCodeOperationFilter>();
                        setup.OperationFilter<SystemIdHeaderOperationFilter>();
                    });

            return builder;
        }
    }
}

