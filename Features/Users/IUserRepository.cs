namespace AppointmentBookingSystem.Features.Users;

public interface IUserRepository
{
    Task AddUserAsync(string username, string passwordHash, string role, CancellationToken cancellationToken);
}
