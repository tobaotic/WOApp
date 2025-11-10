using Dapper;
using Microsoft.Data.Sqlite;
using WOAPI.Interfaces;
using WOAPI.Models;

namespace WOAPI.Repositories;

public class PolicyRepository : IPolicyRepository
{
    private readonly IConfiguration _configuration;

    public PolicyRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<int> CreatePolicy(Policy policy)
    {
        using var connection = new SqliteConnection(_configuration.GetConnectionString("DefaultConnection"));
        var sql = "INSERT INTO Policies (PartnerId, PolicyNumber, PolicyAmount) VALUES (@PartnerId, @PolicyNumber, @PolicyAmount); SELECT last_insert_rowid();";
        var newId = await connection.ExecuteScalarAsync<int>(sql, policy);
        return newId;
    }

    public async Task<IEnumerable<Policy>> GetPoliciesByPartnerId(int partnerId)
    {
        using var connection = new SqliteConnection(_configuration.GetConnectionString("DefaultConnection"));
        return await connection.QueryAsync<Policy>("SELECT * FROM Policies WHERE PartnerId = @PartnerId", new { PartnerId = partnerId });
    }

    public async Task<Policy> GetPolicyById(int id)
    {
        using var connection = new SqliteConnection(_configuration.GetConnectionString("DefaultConnection"));
        return await connection.QuerySingleOrDefaultAsync<Policy>("SELECT * FROM Policies WHERE Id = @Id", new { Id = id });
    }
}
