using Bailiffs.Domain;

namespace Bailiffs.Application.Services;

public interface IDebtorService
{
    Task<IEnumerable<Debtor>> GetAllAsync();
    Task<Debtor?> GetByIdAsync(int id);
    Task<Debtor> CreateAsync(Debtor debtor);
    Task<Debtor?> UpdateAsync(int id, Debtor debtor);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Debtor>> SearchAsync(string searchTerm);
}

