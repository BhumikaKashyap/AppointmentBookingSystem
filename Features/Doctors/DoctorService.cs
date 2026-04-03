using AppointmentBookingSystem.Features.Doctors.Dtos;

namespace AppointmentBookingSystem.Features.Doctors;

public sealed class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _repository;

    public DoctorService(IDoctorRepository repository)
    {
        _repository = repository;
    }

    public async Task AddDoctorAsync(CreateDoctorRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Doctor name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Specialty))
        {
            throw new ArgumentException("Doctor specialty is required.");
        }

        await _repository.AddDoctorAsync(request.Name.Trim(), request.Specialty.Trim(), cancellationToken);
    }

    public async Task<IReadOnlyList<DoctorResponse>> GetDoctorsAsync(CancellationToken cancellationToken)
    {
        var doctors = await _repository.GetDoctorsAsync(cancellationToken);
        return doctors.Select(d => new DoctorResponse
        {
            Id = d.Id,
            Name = d.Name,
            Specialty = d.Specialty
        }).ToList();
    }

    public Task DeleteDoctorAsync(Guid doctorId, CancellationToken cancellationToken)
    {
        return _repository.DeleteDoctorAsync(doctorId, cancellationToken);
    }

    public async Task<IReadOnlyList<DoctorScheduleResponse>> GetDoctorScheduleAsync(Guid doctorId, CancellationToken cancellationToken)
    {
        var schedule = await _repository.GetDoctorScheduleAsync(doctorId, cancellationToken);
        return schedule.Select(s => new DoctorScheduleResponse
        {
            SlotId = s.SlotId,
            SlotTime = s.SlotTime,
            IsBooked = s.IsBooked,
            AppointmentId = s.AppointmentId,
            PatientUsername = s.PatientUsername
        }).ToList();
    }
}
