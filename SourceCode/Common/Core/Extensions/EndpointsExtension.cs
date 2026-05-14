namespace Core.Extensions
{
    public static class EndpointsExtension
    {
        public static IEndpointRouteBuilder AddCustomEndpoints(
            this IEndpointRouteBuilder endpoint,
            string? appName,
            string? esSystem,
            bool isDevelopment)
        {
            endpoint.MapGet(
                "/",
                async context =>
                {
                    await context.Response
                        .WriteAsync(
                            String.Format(
                                    "Welcome to {0} on {1} system in {2} mode",
                                    appName,
                                    esSystem,
                                    isDevelopment ? "development" : "production"));
                });
            return endpoint;
        }
    }
}
