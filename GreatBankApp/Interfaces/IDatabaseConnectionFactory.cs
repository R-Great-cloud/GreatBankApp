using Microsoft.Data.SqlClient;

public interface IDatabaseConnectionFactory
{
    SqlConnection CreateConnection();
}