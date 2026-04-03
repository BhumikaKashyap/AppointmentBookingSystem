using System.Security.Claims;
using AppointmentBookingSystem.Common.Exceptions;
using AppointmentBookingSystem.Features.Appointments.Dtos;

namespace AppointmentBookingSystem.Features.Appointments;

public static class AppointmentEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/appointments/book", async (
            BookAppointmentRequest request,
            IAppointmentService appointmentService,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedException("Invalid user token.");
            }

            await appointmentService.BookAppointmentAsync(userId, request.SlotId, cancellationToken);
            return Results.Ok(new { message = "Appointment booked successfully." });
        })
        .WithTags("Appointments")
        .RequireAuthorization("UserOnly");

        return app;
    }
}
