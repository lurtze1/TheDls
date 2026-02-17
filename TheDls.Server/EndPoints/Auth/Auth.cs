using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TheDls.Server.Models;

namespace TheDls.Server.EndPoints.Auth
{
    public static class Auth
    {
        public static void RegisterAuthEndPoints(this IEndpointRouteBuilder routes)
        {
            var auth = routes.MapGroup("/api/auth");

            // Initiate Google OAuth login
            auth.MapGet("/login/google", (HttpContext context, [FromQuery] string? returnUrl) =>
            {
                var request = context.Request;
                var callbackUrl = $"{request.Scheme}://{request.Host}/api/auth/callback/google";
                var properties = new AuthenticationProperties
                {
                    RedirectUri = callbackUrl,
                    Items = { { "returnUrl", returnUrl ?? "/" } }
                };
                return Results.Challenge(properties, [GoogleDefaults.AuthenticationScheme]);
            });

            // Google OAuth callback
            auth.MapGet("/callback/google", async (
                HttpContext context,
                [FromServices] SignInManager<ApplicationUser> signInManager,
                [FromServices] UserManager<ApplicationUser> userManager,
                [FromServices] IConfiguration configuration) =>
            {
                var authenticateResult = await context.AuthenticateAsync(IdentityConstants.ExternalScheme);

                // Get allowed origins for redirect validation
                var allowedOrigins = configuration.GetSection("AllowedRedirectOrigins").Get<string[]>() ?? [];

                string getSafeRedirectUrl(string? url)
                {
                    if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
                        return "/";

                    // Allow redirects to the same host or configured allowed origins
                    var requestHost = context.Request.Host.Host;
                    if (uri.Host.Equals(requestHost, StringComparison.OrdinalIgnoreCase))
                        return url;

                    if (allowedOrigins.Any(origin =>
                        Uri.TryCreate(origin, UriKind.Absolute, out var allowedUri) &&
                        uri.Host.Equals(allowedUri.Host, StringComparison.OrdinalIgnoreCase) &&
                        uri.Port == allowedUri.Port))
                    {
                        return url;
                    }

                    return "/";
                }

                if (!authenticateResult.Succeeded)
                {
                    return Results.Redirect(getSafeRedirectUrl(authenticateResult.Properties?.Items["returnUrl"]) + "?error=external_auth_failed");
                }

                var externalUser = authenticateResult.Principal;
                var email = externalUser?.FindFirstValue(ClaimTypes.Email);
                var name = externalUser?.FindFirstValue(ClaimTypes.Name);
                var picture = externalUser?.FindFirstValue("picture");
                var providerKey = externalUser?.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(providerKey))
                {
                    return Results.Redirect(getSafeRedirectUrl(authenticateResult.Properties?.Items["returnUrl"]) + "?error=missing_email");
                }

                // Check if user exists
                var user = await userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    // Create new user
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        DisplayName = name ?? email.Split('@')[0],
                        ProfilePictureUrl = picture,
                        EmailConfirmed = true // Trust Google's email verification
                    };

                    var createResult = await userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                    {
                        return Results.Redirect(getSafeRedirectUrl(authenticateResult.Properties?.Items["returnUrl"]) + "?error=user_creation_failed");
                    }

                    // Add external login
                    await userManager.AddLoginAsync(user, new UserLoginInfo(
                        GoogleDefaults.AuthenticationScheme,
                        providerKey,
                        "Google"));
                }
                else
                {
                    // Update profile info from Google
                    user.DisplayName = name ?? user.DisplayName;
                    user.ProfilePictureUrl = picture ?? user.ProfilePictureUrl;
                    await userManager.UpdateAsync(user);

                    // Ensure external login is linked
                    var logins = await userManager.GetLoginsAsync(user);
                    if (!logins.Any(l => l.LoginProvider == GoogleDefaults.AuthenticationScheme))
                    {
                        await userManager.AddLoginAsync(user, new UserLoginInfo(
                            GoogleDefaults.AuthenticationScheme,
                            providerKey,
                            "Google"));
                    }
                }

                // Sign in the user
                await signInManager.SignInAsync(user, isPersistent: true);

                // Clear external cookie
                await context.SignOutAsync(IdentityConstants.ExternalScheme);

                // Get return URL from properties and validate it
                var returnUrl = authenticateResult.Properties?.Items["returnUrl"];
                return Results.Redirect(getSafeRedirectUrl(returnUrl));
            });

            // Logout
            auth.MapPost("/logout", async (
                [FromServices] SignInManager<ApplicationUser> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Ok();
            }).RequireAuthorization();

            // Get current user info
            auth.MapGet("/me", async (
                HttpContext context,
                [FromServices] UserManager<ApplicationUser> userManager) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Results.Unauthorized();
                }

                var user = await userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return Results.Unauthorized();
                }

                var roles = await userManager.GetRolesAsync(user);

                return Results.Ok(new
                {
                    user.Id,
                    user.Email,
                    user.DisplayName,
                    user.ProfilePictureUrl,
                    IsAdmin = roles.Contains("Admin")
                });
            }).RequireAuthorization();

            // Check auth status (public endpoint)
            auth.MapGet("/status", (HttpContext context) =>
            {
                return Results.Ok(new
                {
                    IsAuthenticated = context.User.Identity?.IsAuthenticated ?? false
                });
            });
        }
    }
}
