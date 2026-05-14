namespace CoreLogger.Filter
{
    public class ResultFilter : ResultFilterAttribute
    {
        private readonly AppConfig _appConfig;
        private readonly ICurrentContext _currentContext;
        private readonly ICustomLoggerFactory _customLoggerFactory;
        private readonly Microsoft.Extensions.Logging.ILogger _systemLogger;


        public ResultFilter(
            IOptionsSnapshot<AppConfig> appConfig
            , ICurrentContext currentContext
            , ICustomLoggerFactory customLoggerFactory
            , ILoggerFactory loggerFactory
            )
        {
            _appConfig = appConfig.Value;
            _currentContext = currentContext;
            _customLoggerFactory = customLoggerFactory;
            _systemLogger = loggerFactory.CreateLogger<ResultFilter>();
        }

        public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            try
            {
                var objectValue = (context.Result as ObjectResult)?.Value;
                if (objectValue != null)
                {
                    var metadata = (objectValue as IApiResponse)?.Metadata;


                    if (metadata != null)
                    {
                        metadata.RequestId = context.HttpContext.TraceIdentifier;
                    }


                    if (metadata?.Code.IsSuccessResponseCode() == true)
                    {
                        await next();
                    }
                    else
                    {
                        int systemId = 0;
                        long actorId = 0;
                        string code = metadata?.Code ?? "None";
                        var response = JsonConvert.SerializeObject(objectValue);

                        if (!context.HasAllowAnonymous())
                        {
                            systemId = _currentContext.SystemId;
                            actorId = _currentContext.AccountInfoId;
                        }

                        Log(systemId, actorId, context.HttpContext, code, response);
                        await next();
                    }
                }
                else
                {
                    await next();
                }
            }
            catch (Exception ex)
            {
                _systemLogger.LogError(ex, "[ResultFilter]");
                await next();
                return;
            }
        }

        private void Log(int systemId, long actorId, HttpContext context, string code, string response)
        {
            var stringRequest = string.Empty;
            var request = ObjectExtensions.GetRequest(context, string.Empty);
            if (request.Item1)
            {
                stringRequest = request.Item2;
            }
            else
            {
                _systemLogger.LogInformation($"[LogFailures] GetRequest body fail: {request.Item2}");
            }

            var logger = _customLoggerFactory.CreateServiceLogger("Failures");
            if (logger != null)
            {
                var message = $"{systemId} {actorId} {context.Request.Method} {context.Request.Path} {code} Response:{response} {stringRequest}";
                logger.Information(message);
            }
        }

        public class ObjectResponse
        {
            public ApiResponseMetadata Metadata { get; set; }
        }
    }
}
