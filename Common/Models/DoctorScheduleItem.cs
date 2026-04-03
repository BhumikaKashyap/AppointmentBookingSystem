namespace AppointmentBookingSystem.Common.Models;

public sealed class DoctorScheduleItem
{
    public Guid SlotId { get; init; }
    public DateTime SlotTime { get; init; }
    public bool IsBooked { get; init; }
    public Guid? AppointmentId { get; init; }
    public string? PatientUsername { get; init; }
}
