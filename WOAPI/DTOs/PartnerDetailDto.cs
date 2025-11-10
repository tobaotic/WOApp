
namespace WOAPI.DTOs;

public class PartnerDetailDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string PartnerNumber { get; set; } = string.Empty;
    public string? CroatianPIN { get; set; }
    public int PartnerTypeId { get; set; }
    public string CreatedAtUtc { get; set; } = string.Empty;
    public string CreateByUser { get; set; } = string.Empty;
    public bool IsForeign { get; set; }
    public string ExternalCode { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
}
