using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;
using TheDls.Server.Models;

namespace TheDls.Server.EndPoints.ScrandleScores
{
    public static class ScrandleScoresEndpoint
    {
        public static void RegisterScrandleScoresEndPoints(this IEndpointRouteBuilder routes)
        {
            var scrandles = routes.MapGroup("/api/scrandlescores")
                .RequireAuthorization();

            // Submit today's Scrandle score for the current user
            scrandles.MapPost("/", async (
                HttpContext context,
                [FromServices] TheDlsDb db,
                [FromBody] ScrandleScoreRequest request) =>
            { 

                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Results.Unauthorized();
                }

                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                // Check if user already submitted today
                var alreadyExists = await db.Scrandles
                    .AnyAsync(s => s.UserId == userId && s.TimeAchieved >= today && s.TimeAchieved < tomorrow);

                if (alreadyExists)
                {
                    return Results.Conflict(new { message = "You have already submitted a score today" });
                }

                var score = new ScrandleScore
                {
                    UserId = userId,
                    TimeAchieved = DateTime.UtcNow,
                    Score = request.Score,
                    ResultGrid = request.ResultGrid,
                    Enjoyed = request.Enjoyed,
                    Beatable = request.Beatable
                };

                db.Scrandles.Add(score);
                await db.SaveChangesAsync();
                return Results.Created($"/api/scrandlescores/{score.Id}", score);
            });

            // Get current user's today's Scrandle score
            scrandles.MapGet("/", async (
                HttpContext context,
                [FromServices] TheDlsDb db) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Results.Unauthorized();
                }

                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                var score = await db.Scrandles
                    .Where(s => s.UserId == userId && s.TimeAchieved >= today && s.TimeAchieved < tomorrow)
                    .FirstOrDefaultAsync();

                if (score == null)
                {
                    return Results.NoContent();
                }

                return Results.Ok(score);
            });
        }
    }

    public record ScrandleScoreRequest(
        int Score,
        string? ResultGrid,
        bool Enjoyed,
        bool Beatable);
}