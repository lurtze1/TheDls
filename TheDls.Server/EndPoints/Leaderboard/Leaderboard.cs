using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;

namespace TheDls.Server.EndPoints.Leaderboard
{
    public static class Leaderboard
    {
        public static void RegisterLeaderboardEndPoints(this IEndpointRouteBuilder routes)
        {
            var leaderboard = routes.MapGroup("/api/leaderboard");

            // Get today's Wordle leaderboard
            leaderboard.MapGet("/wordle", async ([FromServices] TheDlsDb db) =>
            {
                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                var scores = await db.Wordles
                    .Include(s => s.User)
                    .Where(s => s.TimeAchieved >= today && s.TimeAchieved < tomorrow)
                    .OrderBy(s => s.Attempts)
                    .ThenBy(s => s.TimeAchieved)
                    .Select(s => new
                    {
                        s.Id,
                        s.UserId,
                        UserDisplayName = s.User!.DisplayName,
                        UserProfilePicture = s.User.ProfilePictureUrl,
                        s.Attempts,
                        s.AttemptsGrid,
                        s.TimeAchieved,
                        s.Enjoyed,
                        s.Beatable
                    })
                    .ToListAsync();

                return Results.Ok(scores);
            });

            // Get today's Scrandle leaderboard
            leaderboard.MapGet("/scrandle", async ([FromServices] TheDlsDb db) =>
            {
                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                var scores = await db.Scrandles
                    .Include(s => s.User)
                    .Where(s => s.TimeAchieved >= today && s.TimeAchieved < tomorrow)
                    .OrderByDescending(s => s.Score)
                    .ThenBy(s => s.TimeAchieved)
                    .Select(s => new
                    {
                        s.Id,
                        s.UserId,
                        UserDisplayName = s.User!.DisplayName,
                        UserProfilePicture = s.User.ProfilePictureUrl,
                        s.Score,
                        s.ResultGrid,
                        s.TimeAchieved,
                        s.Enjoyed,
                        s.Beatable
                    })
                    .ToListAsync();

                return Results.Ok(scores);
            });

            // Get app status including maintenance mode
            leaderboard.MapGet("/status", async ([FromServices] TheDlsDb db) =>
            {
                var settings = await db.AppSettings.FirstOrDefaultAsync();
                return Results.Ok(new
                {
                    MaintenanceMode = settings?.MaintenanceMode ?? false,
                    MaintenanceMessage = settings?.MaintenanceMessage
                });
            });
        }
    }
}
