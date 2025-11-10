using WOAPI.Models;

namespace WOAPI.Interfaces;

public interface IPolicyRepository
{
    Task<int> CreatePolicy(Policy policy);
    Task<IEnumerable<Policy>> GetPoliciesByPartnerId(int partnerId);
    Task<Policy> GetPolicyById(int id);
}