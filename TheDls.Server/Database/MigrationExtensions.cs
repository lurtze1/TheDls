using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;

namespace TheDls.Server.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();

            using TheDlsDb dbContext = scope.ServiceProvider.GetRequiredService<TheDlsDb>();
            dbContext.Database.Migrate();
        }
    }
}
