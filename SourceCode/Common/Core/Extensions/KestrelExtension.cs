namespace Core.Extensions
{
    public static class KestrelExtension
    {
        public static WebApplicationBuilder AddCustomKestrelConfiguration(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<KestrelServerOptions>(builder.Configuration.GetSection("Kestrel"));

            return builder;
        }
    }
}
