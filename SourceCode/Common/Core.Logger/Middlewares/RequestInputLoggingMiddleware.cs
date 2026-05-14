namespace CoreLogger.Middlewares
{
    public class RequestInputLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestInputLoggingMiddleware> _logger;

        public RequestInputLoggingMiddleware(RequestDelegate next, ILogger<RequestInputLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var injectedRequestStream = new MemoryStream();

            try
            {
                // Push RequestId to Serilog LogContext
                using (Serilog.Context.LogContext.PushProperty("RequestId", context.TraceIdentifier))
                {
                    var bodylog = string.Empty;
                    using (var bodyReader = new StreamReader(context.Request.Body))
                    {
                        var bodyAsText = await bodyReader.ReadToEndAsync();
                        if (string.IsNullOrWhiteSpace(bodyAsText) == false)
                        {
                            bodylog += bodyAsText;
                        }

                        var bytesToWrite = Encoding.UTF8.GetBytes(bodyAsText);
                        injectedRequestStream.Write(bytesToWrite, 0, bytesToWrite.Length);
                        injectedRequestStream.Seek(0, SeekOrigin.Begin);
                        context.Request.Body = injectedRequestStream;
                    }

                    _logger.LogInformation(string.Join("  |||  ",
                        $"REQUEST PATH: {context.Request.Method} {context.Request.Path}",
                        $"REQUEST QUERIES: {string.Join("|", context.Request.Query.Select(t => $"{t.Key}: {t.Value}"))}",
                        $"REQUEST BODY: {bodylog?.Replace("\r", "").Replace("\n", "")}"
                    ));

                    await _next.Invoke(context);
                }
            }
            finally
            {
                injectedRequestStream.Dispose();
            }
        }
    }
}
