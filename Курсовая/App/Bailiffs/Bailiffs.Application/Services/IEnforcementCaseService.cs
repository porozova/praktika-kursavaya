using Bailiffs.Domain;

namespace Bailiffs.Application.Services;

public interface IEnforcementCaseService
{
    Task<IEnumerable<EnforcementCase>> GetAllAsync();
    Task<EnforcementCase?> GetByIdAsync(int id);
    Task<EnforcementCase> CreateAsync(EnforcementCase enforcementCase);
    Task<EnforcementCase?> UpdateAsync(int id, EnforcementCase enforcementCase);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<EnforcementCase>> SearchAsync(string searchTerm);
}

