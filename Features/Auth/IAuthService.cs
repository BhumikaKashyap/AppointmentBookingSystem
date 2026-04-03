using AppointmentBookingSystem.Features.Auth.Dtos;

namespace AppointmentBookingSystem.Features.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
