using AppointmentBookingSystem.Features.Slots.Dtos;

namespace AppointmentBookingSystem.Features.Slots;

public interface ISlotService
{
    Task CreateSlotAsync(CreateSlotRequest request, CancellationToken cancellationToken);
}
