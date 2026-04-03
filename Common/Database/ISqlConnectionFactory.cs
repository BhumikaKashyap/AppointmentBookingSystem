using Microsoft.Data.SqlClient;

namespace AppointmentBookingSystem.Common.Database;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}
