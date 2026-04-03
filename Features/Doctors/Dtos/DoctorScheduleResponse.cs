namespace AppointmentBookingSystem.Features.Doctors.Dtos;

public sealed class DoctorScheduleResponse
{
    public Guid SlotId { get; init; }
    public DateTime SlotTime { get; init; }
    public bool IsBooked { get; init; }
    public Guid? AppointmentId { get; init; }
    public string? PatientUsername { get; init; }
}
