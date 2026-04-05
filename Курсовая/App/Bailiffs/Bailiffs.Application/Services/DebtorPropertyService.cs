using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

namespace Bailiffs.Application.Services;

public class DebtorPropertyService : IDebtorPropertyService
{
    private readonly ApplicationContext _context;

    public DebtorPropertyService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DebtorProperty>> GetAllAsync()
    {
        return await _context.DebtorProperties
            .Include(dp => dp.Debtor)
            .ToListAsync();
    }

    public async Task<DebtorProperty?> GetByIdAsync(int id)
    {
        return await _context.DebtorProperties
            .Include(dp => dp.Debtor)
            .FirstOrDefaultAsync(dp => dp.Id == id);
    }

    public async Task<DebtorProperty> CreateAsync(DebtorProperty debtorProperty)
    {
        var debtor = await _context.Debtors.FindAsync(debtorProperty.DebtorId);
        if (debtor == null)
        {
            throw new InvalidOperationException("Должник не найден");
        }

        _context.DebtorProperties.Add(debtorProperty);
        await _context.SaveChangesAsync();
        return debtorProperty;
    }

    public async Task<DebtorProperty?> UpdateAsync(int id, DebtorProperty debtorProperty)
    {
        var existing = await _context.DebtorProperties.FindAsync(id);
        if (existing == null) return null;

        if (existing.DebtorId != debtorProperty.DebtorId)
        {
            var debtor = await _context.Debtors.FindAsync(debtorProperty.DebtorId);
            if (debtor == null)
            {
                throw new InvalidOperationException("Должник не найден");
            }
        }

        existing.DebtorId = debtorProperty.DebtorId;
        existing.PropertyType = debtorProperty.PropertyType;
        existing.Description = debtorProperty.Description;
        existing.EstimatedValue = debtorProperty.EstimatedValue;
        existing.IsArrested = debtorProperty.IsArrested;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var debtorProperty = await _context.DebtorProperties.FindAsync(id);
        if (debtorProperty == null) return false;

        _context.DebtorProperties.Remove(debtorProperty);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<DebtorProperty>> SearchAsync(string searchTerm)
    {
        return await _context.DebtorProperties
            .Include(dp => dp.Debtor)
            .Where(dp => dp.PropertyType.Contains(searchTerm) ||
                        (dp.Description != null && dp.Description.Contains(searchTerm)) ||
                        (dp.Debtor != null && dp.Debtor.FullName.Contains(searchTerm)))
            .ToListAsync();
    }
}

