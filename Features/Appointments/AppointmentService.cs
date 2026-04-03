namespace AppointmentBookingSystem.Features.Appointments;

public sealed class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public Task BookAppointmentAsync(Guid userId, Guid slotId, CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Valid user id is required.");
        }

        if (slotId == Guid.Empty)
        {
            throw new ArgumentException("Valid slot id is required.");
        }

        return _repository.BookAppointmentAsync(userId, slotId, cancellationToken);
    }
}
