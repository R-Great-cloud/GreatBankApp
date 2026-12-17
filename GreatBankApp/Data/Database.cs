using Microsoft.Data.SqlClient;

public static class Database
{
    public static string ConnectionString { get; } =
        "Server=localhost;" +
        "Database=GreatBankDB;" +
        "Integrated Security=True;" +
        "Encrypt=True;" +
        "TrustServerCertificate=True;";
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}