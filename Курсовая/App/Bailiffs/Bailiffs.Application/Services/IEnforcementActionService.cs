using Bailiffs.Domain;

namespace Bailiffs.Application.Services;

public interface IEnforcementActionService
{
    Task<IEnumerable<EnforcementAction>> GetAllAsync();
    Task<EnforcementAction?> GetByIdAsync(int id);
    Task<EnforcementAction> CreateAsync(EnforcementAction enforcementAction);
    Task<EnforcementAction?> UpdateAsync(int id, EnforcementAction enforcementAction);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<EnforcementAction>> SearchAsync(string searchTerm);
}

