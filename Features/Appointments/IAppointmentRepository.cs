namespace AppointmentBookingSystem.Features.Appointments;

public interface IAppointmentRepository
{
    Task BookAppointmentAsync(Guid userId, Guid slotId, CancellationToken cancellationToken);
}
