namespace Core.Extensions
{
    public static class HttpContextExtensions
    {
        public static bool HasAllowAnonymous(this FilterContext context)
        {
            var filters = context.Filters;
            for (var i = 0; i < filters.Count; i++)
            {
                if (filters[i] is IAllowAnonymousFilter)
                {
                    return true;
                }
            }

            // When doing endpoint routing, MVC does not add AllowAnonymousFilters for AllowAnonymousAttributes that
            // were discovered on controllers and actions. To maintain compat with 2.x,
            // we'll check for the presence of IAllowAnonymous in endpoint metadata.
            var endpoint = context.HttpContext.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return true;
            }

            return false;
        }

        public static string GetRequestIP(this IHttpContextAccessor httpContextAccessor, AppConfig appConfig)
        {
            var httpContext = httpContextAccessor?.HttpContext;
            if (httpContext == null)
            {
                return "Unknown";
            }

            string? ipAddress = null;

            // 1. Try to get IP from CloudFlare header (if behind CloudFlare)
            if (httpContext.Request.Headers.TryGetValue("CF-Connecting-IP", out var cfIp) && !string.IsNullOrWhiteSpace(cfIp))
            {
                ipAddress = cfIp.ToString();
            }

            // 2. Try to get IP from X-Forwarded-For header (if behind proxy/load balancer)
            if (string.IsNullOrWhiteSpace(ipAddress) &&
                httpContext.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor) &&
                !string.IsNullOrWhiteSpace(forwardedFor))
            {
                // X-Forwarded-For can contain multiple IPs: "client, proxy1, proxy2"
                // Take the first one (original client IP)
                var ips = forwardedFor.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries);
                ipAddress = ips.FirstOrDefault()?.Trim();
            }

            // 3. Try X-Real-IP header (used by some proxies like Nginx)
            if (string.IsNullOrWhiteSpace(ipAddress) &&
                httpContext.Request.Headers.TryGetValue("X-Real-IP", out var realIp) &&
                !string.IsNullOrWhiteSpace(realIp))
            {
                ipAddress = realIp.ToString();
            }

            // 4. Fallback to RemoteIpAddress (direct connection)
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
            }

            // 5. Handle IPv6 loopback (::1) or IPv4 loopback (127.0.0.1)
            if (string.IsNullOrWhiteSpace(ipAddress) ||
                ipAddress == "::1" ||
                ipAddress == "127.0.0.1")
            {
                ipAddress = "localhost";
            }

            // 6. Clean up IPv6 format (remove ::ffff: prefix for IPv4-mapped IPv6)
            if (ipAddress?.StartsWith("::ffff:") == true)
            {
                ipAddress = ipAddress.Substring(7);
            }

            return ipAddress ?? "Unknown";
        }
    }
}
