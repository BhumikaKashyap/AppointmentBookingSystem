using System.Data;
using AppointmentBookingSystem.Common.Database;
using AppointmentBookingSystem.Common.Exceptions;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Features.Appointments;

public sealed class AppointmentRepository : IAppointmentRepository
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public AppointmentRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task BookAppointmentAsync(Guid userId, Guid slotId, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = _sqlConnectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand("dbo.sp_BookAppointment", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@SlotId", slotId);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException ex) when (
            ex.Message.Contains("Slot already booked", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("Slot is deleted", StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException(ex.Message);
        }
    }
}

