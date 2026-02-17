using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Database;
using TheDls.Server.EndPoints.Admin;
using TheDls.Server.EndPoints.Auth;
using TheDls.Server.EndPoints.Leaderboard;
using TheDls.Server.EndPoints.ScrandleScores;
using TheDls.Server.EndPoints.WordleScores;
using TheDls.Server.Extensions;
using TheDls.Server.Models;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
// Add services to the container.
builder.Services.AddOpenApi();

var googleClientId = config.GetValue<string>("GOOGLE_CLIENT_ID")
    ?? throw new InvalidOperationException("Google ClientId not configured");
var googleClientSecret = config.GetValue<string>("GOOGLE_CLIENT_SECRET")
    ?? throw new InvalidOperationException("Google ClientSecret not configured");

// Build connection string from environment variables or fall back to config
var connectionString = BuildConnectionString(config);
builder.Services.AddDbContext<TheDlsDb>(
    options => options.UseNpgsql(connectionString)
);

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<TheDlsDb>()
.AddDefaultTokenProviders();



builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddGoogle(options =>
{
    options.ClientId = googleClientId;
    options.ClientSecret = googleClientSecret;
    options.Scope.Add("profile");
    options.SaveTokens = true;
});

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = context =>
    {
        // Return 401 for API requests instead of redirecting
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        // Return 403 for API requests instead of redirecting
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// Add authorization policies
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

var app = builder.Build();

// Apply migrations only in Development
// For production, use migration bundles: dotnet ef migrations bundle
if (app.Environment.IsDevelopment())
{
    app.ApplyMigrations();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Seed roles
await app.Services.SeedRolesAsync();

// Authentication & Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Register API endpoints
app.RegisterAuthEndPoints();
app.RegisterLeaderboardEndPoints();
app.RegisterWordleScoresEndPoints();
app.RegisterScrandleScoresEndPoints();
app.RegisterAdminEndPoints();

app.Run();

// Helper function to build connection string from secrets, environment variables, or config
static string BuildConnectionString(IConfiguration configuration)
{
    var host = configuration.GetValue<string>("POSTGRES_HOST") ?? "localhost";
    var port = configuration.GetValue<string>("POSTGRES_PORT") ?? "5432";

    // Try secrets first, then environment variables
    var database = configuration.GetValue<string>("POSTGRES_DB");
    var username = configuration.GetValue<string>("POSTGRES_USER");
    var password = configuration.GetValue<string>("POSTGRES_PASSWORD");

    // If secrets/environment variables are set, build connection string from them
    if (!string.IsNullOrEmpty(database) && !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
    {
        return $"Host={host};Port={port};Database={database};Username={username};Password={password};";
    }
    throw new InvalidOperationException("Database connection string not configured");
}
