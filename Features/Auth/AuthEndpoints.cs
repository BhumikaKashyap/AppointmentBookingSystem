using AppointmentBookingSystem.Features.Auth.Dtos;

namespace AppointmentBookingSystem.Features.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (LoginRequest request, IAuthService authService, CancellationToken cancellationToken) =>
        {
            var response = await authService.LoginAsync(request, cancellationToken);
            return Results.Ok(response);
        })
        .WithTags("Auth")
        .AllowAnonymous();

        return app;
    }
}
