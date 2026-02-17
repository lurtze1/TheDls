using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;
using TheDls.Server.Models;

namespace TheDls.Server.EndPoints.WordleScores
{
    public static class WordleScores
    {
        public static void RegisterWordleScoresEndPoints(this IEndpointRouteBuilder routes)
        {
            var wordles = routes.MapGroup("/api/wordlescores")
                .RequireAuthorization();

            // Submit today's Wordle score for the current user
            wordles.MapPost("/", async (
                HttpContext context,
                [FromServices] TheDlsDb db,
                [FromBody] WordleScoreRequest request) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Results.Unauthorized();
                }

                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                // Check if user already submitted today
                var alreadyExists = await db.Wordles
                    .AnyAsync(s => s.UserId == userId && s.TimeAchieved >= today && s.TimeAchieved < tomorrow);

                if (alreadyExists)
                {
                    return Results.Conflict(new { message = "You have already submitted a score today" });
                }

                var score = new WordleScore
                {
                    UserId = userId,
                    TimeAchieved = DateTime.UtcNow,
                    Attempts = request.Attempts,
                    AttemptsGrid = request.AttemptsGrid,
                    Enjoyed = request.Enjoyed,
                    Beatable = request.Beatable
                };

                db.Wordles.Add(score);
                await db.SaveChangesAsync();
                return Results.Created($"/api/wordlescores/{score.Id}", score);
            });

            // Get current user's today's Wordle score
            wordles.MapGet("/", async (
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

                var score = await db.Wordles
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

    public record WordleScoreRequest(
        int Attempts,
        string? AttemptsGrid,
        bool Enjoyed,
        bool Beatable);
}
