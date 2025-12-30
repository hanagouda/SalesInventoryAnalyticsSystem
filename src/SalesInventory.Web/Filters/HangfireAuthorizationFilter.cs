using Hangfire.Dashboard;

namespace SalesInventory.Web.Filters
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter   // Hangfire requires you to explicitly define authorization, because the dashboard exposes sensitive data.
    {
        public bool Authorize(DashboardContext context)
        {
            // In development, allow all
            var httpContext = context.GetHttpContext();
            var env = httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();

            if (env.IsDevelopment())
                return true;

            // In production, require authentication
            return httpContext.User.Identity?.IsAuthenticated ?? false;
        }
    }
}
