namespace AppointmentBookingSystem.Features.Doctors.Dtos;

public sealed class DoctorResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
}
