namespace AppointmentBookingSystem.Common.Models;

public sealed class AppointmentSlot
{
    public Guid Id { get; init; }
    public Guid DoctorId { get; init; }
    public DateTime SlotTime { get; init; }
    public bool IsBooked { get; init; }
}
