namespace AppointmentBookingSystem.Features.Appointments;

public interface IAppointmentService
{
    Task BookAppointmentAsync(Guid userId, Guid slotId, CancellationToken cancellationToken);
}
