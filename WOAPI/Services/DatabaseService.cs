using Dapper;
using Microsoft.Data.Sqlite;

namespace WOAPI.Services;

public class DatabaseService
{
    private readonly IConfiguration _configuration;

    public DatabaseService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void SetupDatabase()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Database connection string 'DefaultConnection' not found.");
        }

        var dbFilePath = new SqliteConnectionStringBuilder(connectionString).DataSource;
        if (File.Exists(dbFilePath))
        {
            return; // Database already exists
        }

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var setupScript = File.ReadAllText("setup.sql");
        connection.Execute(setupScript);
    }
}
