using Dapper;
using Microsoft.Data.Sqlite;
using WOAPI.Interfaces;
using WOAPI.Models;
using WOAPI.DTOs;
using System.Data;

namespace WOAPI.Repositories;

/// <summary>
/// Repository for handling data operations for the Partner entity.
/// It uses Dapper for data access against a SQLite database.
/// </summary>
public class PartnerRepository : IPartnerRepository
{
	private readonly IConfiguration _configuration;

	/// <summary>
	/// Initializes a new instance of the <see cref="PartnerRepository"/> class.
	/// </summary>
	/// <param name="configuration">The application configuration for accessing the connection string.</param>
	public PartnerRepository(IConfiguration configuration)
	{
		_configuration = configuration;
	}


	/// <summary>
	/// Retrieves all partners from the database, ordered by creation date descending.
	/// </summary>
	/// <returns>An IEnumerable of <see cref="Partner"/> objects.</returns>
	public async Task<IEnumerable<Partner>> GetAllPartners()
	{
		const string sql = @"
            SELECT
                Id,
                FirstName,
                LastName,
                Address,
                PartnerNumber,
                CroatianPIN,
                PartnerTypeId,
                CreatedAtUtc,
                CreateByUser,
                IsForeign,
                ExternalCode,
                Gender
            FROM Partners
            ORDER BY CreatedAtUtc DESC;";

		using var connection = GetDbConnection();
		return await connection.QueryAsync<Partner>(sql);
	}

	/// <summary>
	/// Retrieves a single partner by their unique identifier.
	/// </summary>
	/// <param name="id">The ID of the partner to retrieve.</param>
	/// <returns>A <see cref="Partner"/> object if found; otherwise, null.</returns>
	public async Task<Partner> GetPartnerById(int id)
	{
		const string sql = @"
            SELECT
                Id,
                FirstName,
                LastName,
                Address,
                PartnerNumber,
                CroatianPIN,
                PartnerTypeId,
                CreatedAtUtc,
                CreateByUser,
                IsForeign,
                ExternalCode,
                Gender
            FROM Partners
            WHERE Id = @Id;";

		using var connection = GetDbConnection();
		return await connection.QuerySingleOrDefaultAsync<Partner>(sql, new { Id = id });
	}

	/// <summary>
	/// Creates a new partner in the database.
	/// </summary>
	/// <param name="partner">The partner object containing the data for the new record.</param>
	/// <returns>The ID of the newly created partner.</returns>
	public async Task<int> CreatePartner(Partner partner)
	{
		if (partner == null)
			return 0;

		try {

			// This multi-line query inserts a new partner and then immediately retrieves
			// the auto-generated ID for that row, which is specific to SQLite.
			const string sql = @"
            INSERT INTO Partners (
                FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId,
                CreatedAtUtc, CreateByUser, IsForeign, ExternalCode, Gender
            )
            VALUES (
                @FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN, @PartnerTypeId,
                @CreatedAtUtc, @CreateByUser, @IsForeign, @ExternalCode, @Gender
            );
            SELECT last_insert_rowid();";

			using var connection = GetDbConnection();

			// Use DynamicParameters to add properties from the partner object and set new ones (like CreatedAtUtc)
			// This avoids modifying the input 'partner' object (a "side effect").
			var parameters = new DynamicParameters(partner);

			var newId = await connection.ExecuteScalarAsync<int>(sql, parameters);
			return newId;

		}
		catch (Exception ex) {

			//log error
			Console.WriteLine(" -->  " + ex.Message);
			return 0;
		}


	}

	/// <summary>
	/// Retrieves a list of all partners with aggregated policy data.
	/// This method is optimized for display lists where policy counts and total amounts are needed.
	/// </summary>
	/// <returns>An IEnumerable of <see cref="PartnerDto"/> objects.</returns>
	public async Task<IEnumerable<PartnerDto>> GetAllPartnersDto()
	{
		const string sql = @"
            SELECT
                p.Id,
                p.FirstName || ' ' || p.LastName as FullName,
                p.PartnerNumber,
                p.CroatianPIN,
                p.PartnerTypeId,
                p.CreatedAtUtc,
                p.IsForeign,
                p.Gender,
                COUNT(pol.Id) as PolicyCount,
                CAST(COALESCE(REPLACE(SUM(pol.PolicyAmount), ',', '.'), 0) AS REAL) as PolicyTotalAmount
            FROM Partners p
            LEFT JOIN Policies pol ON p.Id = pol.PartnerId
            GROUP BY p.Id
            ORDER BY p.CreatedAtUtc DESC;";

		using var connection = GetDbConnection();
		return await connection.QueryAsync<PartnerDto>(sql);
	}

	/// <summary>
	/// Retrieves detailed information for a single partner, formatted for a detailed web view.
	/// </summary>
	/// <param name="id">The ID of the partner to retrieve.</param>
	/// <returns>A <see cref="PartnerDetailDto"/> object if found; otherwise, null.</returns>
	public async Task<PartnerDetailDto> GetPartnerByIdWebDto(int id)
	{
		const string sql = @"
            SELECT
                Id,
                FirstName || ' ' || LastName as FullName,
                Address,
                PartnerNumber,
                CroatianPIN,
                PartnerTypeId,
                CreatedAtUtc,
                CreateByUser,
                IsForeign,
                ExternalCode,
                Gender
            FROM Partners
            WHERE Id = @Id;";

		using var connection = GetDbConnection();
		return await connection.QuerySingleOrDefaultAsync<PartnerDetailDto>(sql, new { Id = id });
	}


	/// <summary>
	/// Checks if the provided ExternalCode is unique in the Partners table.
	/// </summary>
	/// <param name="externalCode">The external code to check for uniqueness</param>
	/// <returns>True if the external code is unique, false if it already exists</returns>
	public async Task<bool> IsExternalCodeUnique(string externalCode)
	{
		const string sql = @"
        SELECT COUNT(1)
        FROM Partners
        WHERE ExternalCode = @ExternalCode";

		using var connection = GetDbConnection();
		var count = await connection.ExecuteScalarAsync<int>(sql, new { ExternalCode = externalCode });
		return count == 0;
	}


	/// <summary>
	/// Private helper method to create and return a new SQLite database connection.
	/// </summary>
	/// <returns>A new instance of <see cref="SqliteConnection"/>.</returns>
	private IDbConnection GetDbConnection()
	{
		return new SqliteConnection(_configuration.GetConnectionString("DefaultConnection"));
	}
}