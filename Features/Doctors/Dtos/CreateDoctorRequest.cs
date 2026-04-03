namespace AppointmentBookingSystem.Features.Doctors.Dtos;

public sealed class CreateDoctorRequest
{
    public string Name { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
}
