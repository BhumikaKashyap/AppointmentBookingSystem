using System.Data;
using AppointmentBookingSystem.Common.Database;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Features.Users;

public sealed class UserRepository : IUserRepository
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public UserRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task AddUserAsync(string username, string passwordHash, string role, CancellationToken cancellationToken)
    {
        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.usp_AddUser", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@loginame", username);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@Role", role);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
