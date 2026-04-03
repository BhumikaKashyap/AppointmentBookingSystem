namespace AppointmentBookingSystem.Features.Slots;

public interface ISlotRepository
{
    Task CreateSlotAsync(Guid doctorId, DateTime slotTime, CancellationToken cancellationToken);
}
