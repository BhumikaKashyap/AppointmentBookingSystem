namespace AppointmentBookingSystem.Features.Auth.Dtos;

public sealed class LoginResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
    public string Role { get; init; } = string.Empty;
}
