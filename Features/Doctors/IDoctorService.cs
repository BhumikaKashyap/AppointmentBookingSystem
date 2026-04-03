using AppointmentBookingSystem.Features.Doctors.Dtos;

namespace AppointmentBookingSystem.Features.Doctors;

public interface IDoctorService
{
    Task AddDoctorAsync(CreateDoctorRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<DoctorResponse>> GetDoctorsAsync(CancellationToken cancellationToken);
    Task DeleteDoctorAsync(Guid doctorId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DoctorScheduleResponse>> GetDoctorScheduleAsync(Guid doctorId, CancellationToken cancellationToken);
}
