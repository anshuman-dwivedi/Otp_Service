using System.Security.Claims;

namespace OtpSsoAuth.EndPoints;

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this WebApplication app)
    {
        app.MapGet("/profile", (ClaimsPrincipal user) =>
        {
            var email = user.FindFirstValue(ClaimTypes.Email);
            return Results.Ok($"Welcome {email}");
        }).RequireAuthorization();
    }
}
