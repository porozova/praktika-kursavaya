using Bailiffs.Domain;

namespace Bailiffs.Application.Services;

public interface IBailiffService
{
    Task<IEnumerable<Bailiff>> GetAllAsync();
    Task<Bailiff?> GetByIdAsync(int id);
    Task<Bailiff> CreateAsync(Bailiff bailiff);
    Task<Bailiff?> UpdateAsync(int id, Bailiff bailiff);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Bailiff>> SearchAsync(string searchTerm);
}

