using AppSetting;
using AppSetting.Extensions;
using AppSetting.Models;
using Common.Core.Extensions;
using CoreLogger.Extensions;

var assemblyFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
var appName = typeof(Program).Assembly.GetName().Name;
var esSystem = args.Length > 0 ? args[0] : AppSettingConstants.SystemName;

// Bootstrap logger for startup errors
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

    // Custom configs
    builder.AddCustomLogger(appConfig, builder.Configuration, LogFormat.LogFormatWithScope(appConfig.ServiceName))
        .AddCustomAuthentication()
        .AddCustomKestrelConfiguration();

    // Add system management context
    var provider = builder.Configuration.GetValue<string>("Provider", AppSettingConstants.DBProviderName);
    var cnnString = DBConnectionDefault.GetConnectionString(
        builder.Configuration,
        DBConnectionDefault.SystemManagement,
        DevelopmentMode.IsDevelopment);

    builder.Services
        .AddDbContext<SystemManagementContext>(
            optionsBuilder => optionsBuilder.AddCustomDBContext(provider, cnnString, DevelopmentMode.IsDevelopment));

    // Add Redis cache
    var redisSetting = new RedisSetting();
    builder.Configuration.Bind("Redis", redisSetting);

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

    // Regist scoped
    builder.Services.ResolveAPIHandlerDependency().ResolveServiceHelperDependency();
    builder.Services.AddScoped(typeof(IBaseRepository<,>), typeof(BaseRepository<,>));
    builder.Services.AddScoped<ISystemManagementUoW, SystemManagementUoW>();
    builder.Services.AddScoped<ISystemSettingRepository, SystemSettingRepository>();
    builder.Services.AddScoped<ICurrentContext, CurrentHttpContext>();


    // HttpClient factory for proxying Keycloak requests
    builder.Services.AddHttpClient();


    // Add services to the container.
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

    // Add swagger
    builder.AddCustomSwaggerGen();

    builder.Services.Configure<AppConfig>(builder.Configuration);

    var app = builder.Build();

    // Configure the HTTP request pipeline.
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