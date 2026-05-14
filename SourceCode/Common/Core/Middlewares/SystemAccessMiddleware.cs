namespace Core.Middlewares;

public class SystemAccessMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SystemAccessMiddleware> _logger;

    public SystemAccessMiddleware(RequestDelegate next, ILogger<SystemAccessMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip validation for non-authenticated requests or public endpoints
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        // Skip for authentication/health check endpoints
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
        if (path.Contains("/authentication") ||
            path.Contains("/health") ||
            path.Contains("/swagger") ||
            path.Contains("/.well-known"))
        {
            await _next(context);
            return;
        }

        // Get systemId from header
        var systemIdHeader = context.Request.Headers["X-System-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(systemIdHeader))
        {
            _logger.LogWarning("Missing X-System-Id header for authenticated request");
            //context.Response.StatusCode = 400;
            //await context.Response
            //    .WriteAsJsonAsync(new { error = "MissingSystemId", message = "X-System-Id header is required" });
            //return;
            await _next(context);
            return;
        }

        // Get systemAccess from token claims
        var systemId = context.User.FindFirst(CustomTokenClaims.SystemId)?.Value ?? string.Empty;

        if (systemId != systemIdHeader)
        {
            _logger.LogWarning(
                "System access denied. User: {Username}, RequestedSystemId: {SystemId}, AllowedSystems: {systemId}",
                context.User.Identity.Name,
                systemIdHeader,
                systemId);

            context.Response.StatusCode = 403;
            await context.Response
                .WriteAsJsonAsync(
                    new { error = "SystemAccessDeny", message = $"Access denied for system {systemIdHeader}" });
            return;
        }

        await _next(context);
    }
}

public static class SystemAccessMiddlewareExtensions
{
    public static IApplicationBuilder UseSystemAccessValidation(this IApplicationBuilder builder)
    { return builder.UseMiddleware<SystemAccessMiddleware>(); }
}
