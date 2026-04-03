namespace AppointmentBookingSystem.Features.Slots.Dtos;

public sealed class CreateSlotRequest
{
    public Guid DoctorId { get; init; }
    public DateTime SlotTime { get; init; }
}
