using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

namespace Bailiffs.Application.Services;

public class DebtorService : IDebtorService
{
    private readonly ApplicationContext _context;

    public DebtorService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Debtor>> GetAllAsync()
    {
        return await _context.Debtors.ToListAsync();
    }

    public async Task<Debtor?> GetByIdAsync(int id)
    {
        return await _context.Debtors.FindAsync(id);
    }

    public async Task<Debtor> CreateAsync(Debtor debtor)
    {
        _context.Debtors.Add(debtor);
        await _context.SaveChangesAsync();
        return debtor;
    }

    public async Task<Debtor?> UpdateAsync(int id, Debtor debtor)
    {
        var existing = await _context.Debtors.FindAsync(id);
        if (existing == null) return null;

        existing.FullName = debtor.FullName;
        existing.Passport = debtor.Passport;
        existing.Address = debtor.Address;
        existing.Phone = debtor.Phone;
        existing.IsActive = debtor.IsActive;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var debtor = await _context.Debtors
            .Include(d => d.DebtorProperties)
            .Include(d => d.EnforcementCases)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (debtor == null) return false;

        if (debtor.DebtorProperties.Any() || debtor.EnforcementCases.Any())
        {
            throw new InvalidOperationException("Нельзя удалить должника, у которого есть имущество или исполнительные производства");
        }

        _context.Debtors.Remove(debtor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Debtor>> SearchAsync(string searchTerm)
    {
        return await _context.Debtors
            .Where(d => d.FullName.Contains(searchTerm) ||
                       (d.Passport != null && d.Passport.Contains(searchTerm)) ||
                       (d.Address != null && d.Address.Contains(searchTerm)) ||
                       (d.Phone != null && d.Phone.Contains(searchTerm)))
            .ToListAsync();
    }
}

