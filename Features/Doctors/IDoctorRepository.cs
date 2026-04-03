using AppointmentBookingSystem.Common.Models;

namespace AppointmentBookingSystem.Features.Doctors;

public interface IDoctorRepository
{
    Task AddDoctorAsync(string name, string specialty, CancellationToken cancellationToken);
    Task<IReadOnlyList<Doctor>> GetDoctorsAsync(CancellationToken cancellationToken);
    Task DeleteDoctorAsync(Guid doctorId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DoctorScheduleItem>> GetDoctorScheduleAsync(Guid doctorId, CancellationToken cancellationToken);
}
