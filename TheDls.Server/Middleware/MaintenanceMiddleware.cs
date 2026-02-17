using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;
using TheDls.Server.EndPoints.Admin;
using TheDls.Server.EndPoints.Maintenance;
using TheDls.Server.Models;

namespace TheDls.Server.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;
        public MaintenanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context, TheDlsDb db)
        {
            AppSettings settings = await db.AppSettings.FirstOrDefaultAsync();
            if (settings?.MaintenanceMode == true && context.Request.Path.StartsWithSegments(Maintenance.MaintenanceEndpoint) == false)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync(settings.MaintenanceMessage ?? "The site is currently under maintenance. Please try again later.");
                return;
            }
            await _next(context);
        }
    }
}
