using AppointmentBookingSystem.Features.Slots.Dtos;

namespace AppointmentBookingSystem.Features.Slots;

public static class SlotEndpoints
{
    public static IEndpointRouteBuilder MapSlotEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/slots", async (CreateSlotRequest request, ISlotService slotService, CancellationToken cancellationToken) =>
        {
            await slotService.CreateSlotAsync(request, cancellationToken);
            return Results.Created("/api/slots", null);
        })
        .WithTags("Slots")
        .RequireAuthorization("AdminOnly");

        return app;
    }
}
