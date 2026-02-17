using Microsoft.AspNetCore.Mvc;
using TheDls.Server.Database;
using Microsoft.EntityFrameworkCore;

namespace TheDls.Server.EndPoints.Maintenance
{
    public static class Maintenance
    {
        public const string MaintenanceEndpoint = "/api/maintenance";

        public static void RegisterMaintenanceEndPoints(this IEndpointRouteBuilder routes)
        {
            var maintenance = routes.MapGroup(MaintenanceEndpoint);

            // Get maintenance mode status
            maintenance.MapGet("/", async ([FromServices] TheDlsDb db) =>
                {
                    var settings = await db.AppSettings.FirstOrDefaultAsync();
                    return Results.Ok(new
                    {
                        MaintenanceMode = settings?.MaintenanceMode ?? false,
                        Message = settings?.MaintenanceMessage
                    });
                });
        }
    }
}
