using AppointmentBookingSystem.Common.Models;

namespace AppointmentBookingSystem.Common.Auth;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}
