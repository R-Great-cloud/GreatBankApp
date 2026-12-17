using Microsoft.Data.SqlClient;

public class DatabaseConnectionFactory : IDatabaseConnectionFactory
{
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(Database.ConnectionString);
    }
}