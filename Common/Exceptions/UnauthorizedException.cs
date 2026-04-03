namespace AppointmentBookingSystem.Common.Exceptions;

public sealed class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message) : base(message, StatusCodes.Status401Unauthorized)
    {
    }
}
