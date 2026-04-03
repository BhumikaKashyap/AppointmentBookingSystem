namespace AppointmentBookingSystem.Features.Doctors;

public static class DoctorEndpoints
{
    public static IEndpointRouteBuilder MapDoctorEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/doctors", async (IDoctorService doctorService, Dtos.CreateDoctorRequest request, CancellationToken cancellationToken) =>
        {
            await doctorService.AddDoctorAsync(request, cancellationToken);
            return Results.Created("/api/doctors", null);
        })
        .WithTags("Doctors")
        .RequireAuthorization("AdminOnly");

        app.MapGet("/api/doctors", async (IDoctorService doctorService, CancellationToken cancellationToken) =>
        {
            var doctors = await doctorService.GetDoctorsAsync(cancellationToken);
            return Results.Ok(doctors);
        })
        .WithTags("Doctors")
        .RequireAuthorization();

        app.MapDelete("/api/doctors/{id:guid}", async (Guid id, IDoctorService doctorService, CancellationToken cancellationToken) =>
        {
            await doctorService.DeleteDoctorAsync(id, cancellationToken);
            return Results.NoContent();
        })
        .WithTags("Doctors")
        .RequireAuthorization("AdminOnly");

        app.MapGet("/api/doctors/{doctorId:guid}/schedule", async (Guid doctorId, IDoctorService doctorService, CancellationToken cancellationToken) =>
        {
            var schedule = await doctorService.GetDoctorScheduleAsync(doctorId, cancellationToken);
            return Results.Ok(schedule);
        })
        .WithTags("Doctors")
        .RequireAuthorization("DoctorOrAdmin");

        return app;
    }
}
