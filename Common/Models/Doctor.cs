namespace AppointmentBookingSystem.Common.Models;

public sealed class Doctor
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
}
