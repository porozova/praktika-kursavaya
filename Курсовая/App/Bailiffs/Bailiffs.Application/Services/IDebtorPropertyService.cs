using Bailiffs.Domain;

namespace Bailiffs.Application.Services;

public interface IDebtorPropertyService
{
    Task<IEnumerable<DebtorProperty>> GetAllAsync();
    Task<DebtorProperty?> GetByIdAsync(int id);
    Task<DebtorProperty> CreateAsync(DebtorProperty debtorProperty);
    Task<DebtorProperty?> UpdateAsync(int id, DebtorProperty debtorProperty);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<DebtorProperty>> SearchAsync(string searchTerm);
}

