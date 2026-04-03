using System.Data;
using AppointmentBookingSystem.Common.Database;
using AppointmentBookingSystem.Common.Models;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Features.Doctors;

public sealed class DoctorRepository : IDoctorRepository
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public DoctorRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task AddDoctorAsync(string name, string specialty, CancellationToken cancellationToken)
    {
        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_AddDoctor", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@Name", name);
        command.Parameters.AddWithValue("@Specialty", specialty);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Doctor>> GetDoctorsAsync(CancellationToken cancellationToken)
    {
        var doctors = new List<Doctor>();

        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetDoctors", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            doctors.Add(new Doctor
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Specialty = reader.GetString(reader.GetOrdinal("Specialty"))
            });
        }

        return doctors;
    }

    public async Task DeleteDoctorAsync(Guid doctorId, CancellationToken cancellationToken)
    {
        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_DeleteDoctor", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@Id", doctorId);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DoctorScheduleItem>> GetDoctorScheduleAsync(Guid doctorId, CancellationToken cancellationToken)
    {
        var schedule = new List<DoctorScheduleItem>();

        await using var connection = _sqlConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetDoctorSchedule", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@DoctorId", doctorId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            schedule.Add(new DoctorScheduleItem
            {
                SlotId = reader.GetGuid(reader.GetOrdinal("SlotId")),
                SlotTime = reader.GetDateTime(reader.GetOrdinal("SlotTime")),
                IsBooked = reader.GetBoolean(reader.GetOrdinal("IsBooked")),
                AppointmentId = reader.IsDBNull(reader.GetOrdinal("AppointmentId"))
                    ? null
                    : reader.GetGuid(reader.GetOrdinal("AppointmentId")),
                PatientUsername = reader.IsDBNull(reader.GetOrdinal("PatientUsername"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("PatientUsername"))
            });
        }

        return schedule;
    }
}

