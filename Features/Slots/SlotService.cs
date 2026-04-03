using AppointmentBookingSystem.Features.Slots.Dtos;

namespace AppointmentBookingSystem.Features.Slots;

public sealed class SlotService : ISlotService
{
    private readonly ISlotRepository _repository;

    public SlotService(ISlotRepository repository)
    {
        _repository = repository;
    }

    public Task CreateSlotAsync(CreateSlotRequest request, CancellationToken cancellationToken)
    {
        if (request.DoctorId == Guid.Empty)
        {
            throw new ArgumentException("DoctorId is required.");
        }

        if (request.SlotTime == default)
        {
            throw new ArgumentException("SlotTime is required.");
        }

        return _repository.CreateSlotAsync(request.DoctorId, request.SlotTime, cancellationToken);
    }
}
