namespace WOAPI.Models;

public class Partner
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Address { get; set; } = string.Empty;
	public required string PartnerNumber { get; set; }
    public string? CroatianPIN { get; set; } = string.Empty;
	public required int PartnerTypeId { get; set; }
    public required string CreatedAtUtc { get; set; }
    public required string CreateByUser { get; set; }
    public required bool IsForeign { get; set; }
	public string? ExternalCode { get; set; } = null;
	public required string Gender { get; set; }
}
