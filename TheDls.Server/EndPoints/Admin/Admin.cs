using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;
using TheDls.Server.Models;

namespace TheDls.Server.EndPoints.Admin
{
    public static class Admin
    {
        public const string AdminEndpoint = "/api/admin";
        public static void RegisterAdminEndPoints(this IEndpointRouteBuilder routes)
        {
            var admin = routes.MapGroup(AdminEndpoint)
                .RequireAuthorization("AdminOnly");

            // List all users
            admin.MapGet("/users", async ([FromServices] UserManager<ApplicationUser> userManager) =>
            {
                var users = userManager.Users.Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.DisplayName,
                    u.ProfilePictureUrl
                }).ToList();

                return Results.Ok(users);
            });

            // Get all scores for a specific date (for admin management)
            admin.MapGet("/scores/{date}", async (
                [FromServices] TheDlsDb db,
                [FromRoute] DateOnly date) =>
            {
                var startOfDay = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                var endOfDay = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

                var wordleScores = await db.Wordles
                    .Include(s => s.User)
                    .Where(s => s.TimeAchieved >= startOfDay && s.TimeAchieved <= endOfDay)
                    .Select(s => new
                    {
                        s.Id,
                        Type = "wordle",
                        s.UserId,
                        UserDisplayName = s.User!.DisplayName,
                        s.TimeAchieved,
                        s.Attempts,
                        s.AttemptsGrid
                    })
                    .ToListAsync();

                var scrandleScores = await db.Scrandles
                    .Include(s => s.User)
                    .Where(s => s.TimeAchieved >= startOfDay && s.TimeAchieved <= endOfDay)
                    .Select(s => new
                    {
                        s.Id,
                        Type = "scrandle",
                        s.UserId,
                        UserDisplayName = s.User!.DisplayName,
                        s.TimeAchieved,
                        s.Score,
                        s.ResultGrid
                    })
                    .ToListAsync();

                return Results.Ok(new { wordleScores, scrandleScores });
            });

            // Clear a specific score
            admin.MapDelete("/scores/wordle/{id:guid}", async (
                [FromServices] TheDlsDb db,
                [FromRoute] Guid id) =>
            {
                var score = await db.Wordles.FindAsync(id);
                if (score == null)
                {
                    return Results.NotFound();
                }

                db.Wordles.Remove(score);
                await db.SaveChangesAsync();
                return Results.Ok();
            });

            admin.MapDelete("/scores/scrandle/{id:guid}", async (
                [FromServices] TheDlsDb db,
                [FromRoute] Guid id) =>
            {
                var score = await db.Scrandles.FindAsync(id);
                if (score == null)
                {
                    return Results.NotFound();
                }

                db.Scrandles.Remove(score);
                await db.SaveChangesAsync();
                return Results.Ok();
            });
        }
    }

    public record MaintenanceRequest(bool Enabled, string? Message);
}
