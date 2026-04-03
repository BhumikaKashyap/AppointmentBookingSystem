using System.Data;
using AppointmentBookingSystem.Common.Database;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Features.Slots;

public sealed class SlotRepository : ISlotRepository
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public SlotRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task CreateSlotAsync(Guid doctorId, DateTime slotTime, CancellationToken cancellationToken)
    {
        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_CreateSlot", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@DoctorId", doctorId);
        command.Parameters.AddWithValue("@SlotTime", slotTime);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

