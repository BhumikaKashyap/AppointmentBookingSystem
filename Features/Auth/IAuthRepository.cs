using AppointmentBookingSystem.Common.Models;

namespace AppointmentBookingSystem.Features.Auth;

public interface IAuthRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
}
