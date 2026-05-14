using AccountManagement.API.Consumers;
using AccountManagement.API.Services.Keycloak;
using AccountManagement.DataAccess.DataLayer;
using AccountManagement.DataAccess.Repositories.Individual;
using AccountManagement.DataAccess.Repositories.UnitOfWork;
using AppSetting.Models;
using Common.Core.Extensions;
using Common.Core.Repositories;
using Common.Core.Utilities.EmailSender;
using Core.APIResponse;
using Core.Jobs;
using Core.Utilities.Default;
using CoreLogger.Extensions;
using CoreLogger.Filter;
using Google.Api.Ads.Common.Config;
using RedisCache;
using RedisCache.Enums;
using RedisCache.Implementations;

var assemblyFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
var appName = typeof(Program).Assembly.GetName().Name;
var esSystem = args.Length > 0 ? args[0] : AppSettingConstants.SystemName;

// Bootstrap logger for startup errors (before full configuration)
Log.Logger = new LoggerConfiguration()
    .MinimumLevel
    .Information()
    .WriteTo
    .Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.AddCustomAppConfiguration(assemblyFolder);
    var appConfig = builder.Configuration.Get<AppConfig>();
    var accountServiceConfig = builder.Configuration.Get<AccountServiceConfig>();
    var syncKeycloakQueueEndpoint = string.IsNullOrWhiteSpace(accountServiceConfig?.RabbitMQEndpoints?.SyncKeycloakInfo_Endpoint)
        ? "sync-keycloak-info"
        : accountServiceConfig.RabbitMQEndpoints.SyncKeycloakInfo_Endpoint;


    // Custom configs - This configures Serilog with Elastic APM sink
    builder.AddCustomLogger(appConfig, builder.Configuration, LogFormat.LogFormatWithScope(appConfig.ServiceName))
        .AddCustomAuthentication()
        .AddCustomKestrelConfiguration();

    // Configure AppConfig
    builder.Services.Configure<AppConfig>(builder.Configuration);

    // Database context
    var provider = builder.Configuration.GetValue<string>("Provider", AppSettingConstants.DBProviderName);
    var cnnString = DBConnectionDefault.GetConnectionString(
        builder.Configuration,
        DBConnectionDefault.AccountManagement,
        DevelopmentMode.IsDevelopment);
    ;

    builder.Services
        .AddDbContext<AccountManagementContext>(
            optionsBuilder => optionsBuilder.AddCustomDBContext(provider, cnnString, DevelopmentMode.IsDevelopment));

    // Email sender settings
    var emailSenderConfig = new EmailSenderConfiguration();
    builder.Configuration.Bind("EmailSenderConfiguration", emailSenderConfig);
    builder.Services.AddSingleton(emailSenderConfig);

    // Regist scoped
    builder.Services.ResolveAPIHandlerDependency();
    builder.Services.AddScoped(typeof(IBaseRepository<,>), typeof(BaseRepository<,>));
    builder.Services.AddScoped<IAccountManagementUoW, AccountManagementUoW>();
    builder.Services.AddScoped<IAccountGroupRepository, AccountGroupRepository>();
    builder.Services.AddScoped<IAccountRepository, AccountRepository>();
    builder.Services.AddScoped<ICurrentContext, CurrentHttpContext>();
    builder.Services.AddScoped<IKeycloakAdminService, KeycloakAdminService>();
    // Add masstransit
    builder.Services
        .AddMassTransit(
            x =>
            {
                // Register consumers
                x.AddConsumer<SyncKeycloakInfoConsumer>();

                x.UsingRabbitMq(
                    (context, cfg) =>
                    {
                        cfg.AddCustomHost(builder);

                        cfg.ReceiveEndpoint(
                            syncKeycloakQueueEndpoint,
                            ep =>
                            {
                                ep.PrefetchCount = 32;

                                // Retry 
                                ep.UseMessageRetry(r => r.Interval(2, TimeSpan.FromMilliseconds(100)));

                                ep.ConfigureConsumer<SyncKeycloakInfoConsumer>(context);
                            });
                    });
            });
    builder.Services.AddSingleton<IBus>(provider => provider.GetRequiredService<IBusControl>());
    builder.Services.AddHostedService<BusControlJob>();

    // Add Redis cache
    var redisSetting = appConfig.Redis;

    builder.Services
        .Configure<RedisCacheOptions>(
            options =>
            {
                options.RedisCacheConnectionName = eRedisCacheConnectionName.Default;
            });

    builder.Services
        .AddStackExchangeRedisCache(
            options =>
            {
                options.Configuration = redisSetting.GetRedisConnectionString();
            });

    builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

    // Add services to the Controllers & Swagger.
    builder.Services
        .AddControllers(
            options =>
            {
                options.Filters.Add<ResultFilter>();
            })
        .AddJsonOptions(
            options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

    // Add this HttpClient configuration for Keycloak
    builder.Services
        .AddHttpClient(
            LeusHTTPClientName.Keycloak,
            c =>
            {
                c.BaseAddress = new Uri(appConfig.KeyCloak.ServerUrl);
            })
        .ConfigurePrimaryHttpMessageHandler(
            _ => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (sender, cert, chain, sslPolicyErrors) =>
                    {
                        return true;
                    }
            });

    // Add HttpClient factory
    var serviceUrlsSetting = new ServiceUrlsSetting();
    builder.Configuration.Bind("ServiceUrls", serviceUrlsSetting);

    builder.Services.AddHttpClient();
    // Add HttpClient configuration for SystemManagement (bypass SSL for internal services)
    builder.Services
        .AddHttpClient(
            LeusHTTPClientName.SystemManagement,
            c =>
            {
                c.BaseAddress = new Uri(serviceUrlsSetting.SystemManagementUrl);
            })
        .ConfigurePrimaryHttpMessageHandler(
            _ => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (sender, cert, chain, sslPolicyErrors) =>
                    {
                        return true;
                    }
            });

    // Add swagger
    builder.AddCustomSwaggerGen(appConfig?.ServiceName);

    builder.Services.Configure<AppConfig>(builder.Configuration);
    builder.Services.Configure<AccountServiceConfig>(builder.Configuration);

    var app = builder.Build();

    // Configure the HTTP request Pipeline
    if (DevelopmentMode.IsDevelopment)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app
        .UseCustomLogger()
        .UseRequestInputLoggingMiddleware();

    app.AddWebConfiguration()
        .AddCors()
        .AddWebAuthorization()
        .UseSystemAccessValidation()
        .UseMiddleware<ApiResponseWrapperMiddleware>();

    app.UseHttpsRedirection();

    app.UseStaticFiles();
    app.MapControllers();
    app.UseEndpoints(
        endpoints =>
        {
            endpoints.AddCustomEndpoints(appName, esSystem, DevelopmentMode.IsDevelopment);
        });

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application {AppName} terminated unexpectedly", appName);
    throw;
}
finally
{
    Log.CloseAndFlush();
}
