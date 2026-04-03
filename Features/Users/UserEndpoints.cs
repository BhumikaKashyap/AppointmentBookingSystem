using AppointmentBookingSystem.Features.Users.Dtos;

namespace AppointmentBookingSystem.Features.Users;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/users", async (CreateUserRequest request, IUserService userService, CancellationToken cancellationToken) =>
        {
            await userService.AddUserAsync(request, cancellationToken);
            return Results.Created("/api/users", new { message = "User created successfully." });
        })
        .WithTags("Users")
        .RequireAuthorization("AdminOnly");

        return app;
    }
}
