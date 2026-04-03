using AppointmentBookingSystem.Features.Users.Dtos;

namespace AppointmentBookingSystem.Features.Users;

public interface IUserService
{
    Task AddUserAsync(CreateUserRequest request, CancellationToken cancellationToken);
}
