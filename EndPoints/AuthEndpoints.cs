using OtpSsoAuth.AuthService;

namespace OtpSsoAuth.EndPoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // Generate OTP
        app.MapPost("/auth/generate-otp", async (
            GenerateOtpRequest request,
            OtpService otpService) =>
        {
            var otp = await otpService.GenerateOtpAsync(request.Email);

            // For local testing only
            return Results.Ok(new { otp });
        });

        // Verify OTP
        app.MapPost("/auth/verify-otp", async (
            OtpRequest request,
            OtpService otpService,
            JwtTokenService jwt) =>
        {
            var valid = await otpService.ValidateOtpAsync(
                request.Email, request.Otp);

            if (!valid)
                return Results.BadRequest("Invalid OTP");

            var token = jwt.GenerateToken(request.Email);
            return Results.Ok(new { token });
        });
    }
}

public record GenerateOtpRequest(string Email);
public record OtpRequest(string Email, string Otp);
