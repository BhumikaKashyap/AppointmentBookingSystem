using AppointmentBookingSystem.Common.Exceptions;
using AppointmentBookingSystem.Features.Users.Dtos;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Features.Users;

public sealed class UserService : IUserService
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "User",
        "Doctor"
    };

    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task AddUserAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            throw new ArgumentException("Username is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException("Password is required.");
        }

        if (!AllowedRoles.Contains(request.Role.Trim()))
        {
            throw new ArgumentException("Role must be either 'User' or 'Doctor'.");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password.Trim());

        try
        {
            await _repository.AddUserAsync(request.Username.Trim(), passwordHash, request.Role.Trim(), cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ConflictException("Username already exists.");
        }
    }
}
