namespace Core.Extensions
{
    public static class WebApplicationExtension
    {
        public static WebApplication AddWebConfiguration(this WebApplication app)
        {
            app.UseRouting();
            app.Use(
                async (context, next) =>
                {
                    await next();
                });

            return app;
        }

        public static WebApplication AddWebAuthentication(this WebApplication app)
        {
            app.UseAuthentication();
            return app;
        }

        public static WebApplication AddWebAuthorization(this WebApplication app)
        {
            app.UseAuthorization();

            return app;
        }

        public static WebApplication UseSystemAccessValidation(this WebApplication app)
        {
            app.UseMiddleware<Core.Middlewares.SystemAccessMiddleware>();
            return app;
        }

        public static WebApplication AddCors(this WebApplication app)
        {
            // Fix issue for Cors
            app.UseCors("WSSPolicy");
            app.UseOutputCache();

            return app;
        }
    }
}
