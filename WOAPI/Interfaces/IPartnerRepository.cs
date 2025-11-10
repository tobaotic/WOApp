using WOAPI.Models;
using WOAPI.DTOs;

namespace WOAPI.Interfaces;

public interface IPartnerRepository
{
    Task<IEnumerable<Partner>> GetAllPartners();
    Task<Partner> GetPartnerById(int id);
    Task<int> CreatePartner(Partner partner);
    Task<IEnumerable<PartnerDto>> GetAllPartnersDto();
    Task<PartnerDetailDto> GetPartnerByIdWebDto(int id);
    Task<bool> IsExternalCodeUnique(string externalCode);
}
