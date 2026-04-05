using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

namespace Bailiffs.Application.Services;

public class EnforcementCaseService : IEnforcementCaseService
{
    private readonly ApplicationContext _context;

    public EnforcementCaseService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EnforcementCase>> GetAllAsync()
    {
        return await _context.EnforcementCases
            .Include(ec => ec.Debtor)
            .Include(ec => ec.Bailiff)
            .ToListAsync();
    }

    public async Task<EnforcementCase?> GetByIdAsync(int id)
    {
        return await _context.EnforcementCases
            .Include(ec => ec.Debtor)
            .Include(ec => ec.Bailiff)
            .FirstOrDefaultAsync(ec => ec.Id == id);
    }

    public async Task<EnforcementCase> CreateAsync(EnforcementCase enforcementCase)
    {
        var debtor = await _context.Debtors.FindAsync(enforcementCase.DebtorId);
        if (debtor == null)
        {
            throw new InvalidOperationException("Должник не найден");
        }

        var bailiff = await _context.Bailiffs.FindAsync(enforcementCase.BailiffId);
        if (bailiff == null)
        {
            throw new InvalidOperationException("Судебный пристав не найден");
        }

        var duplicate = await _context.EnforcementCases
            .FirstOrDefaultAsync(ec => ec.CaseNumber == enforcementCase.CaseNumber);
        
        if (duplicate != null)
        {
            throw new InvalidOperationException($"Исполнительное производство с номером '{enforcementCase.CaseNumber}' уже существует");
        }

        _context.EnforcementCases.Add(enforcementCase);
        await _context.SaveChangesAsync();
        return enforcementCase;
    }

    public async Task<EnforcementCase?> UpdateAsync(int id, EnforcementCase enforcementCase)
    {
        var existing = await _context.EnforcementCases.FindAsync(id);
        if (existing == null) return null;

        if (existing.DebtorId != enforcementCase.DebtorId)
        {
            var debtor = await _context.Debtors.FindAsync(enforcementCase.DebtorId);
            if (debtor == null)
            {
                throw new InvalidOperationException("Должник не найден");
            }
        }

        if (existing.BailiffId != enforcementCase.BailiffId)
        {
            var bailiff = await _context.Bailiffs.FindAsync(enforcementCase.BailiffId);
            if (bailiff == null)
            {
                throw new InvalidOperationException("Судебный пристав не найден");
            }
        }

        var duplicate = await _context.EnforcementCases
            .FirstOrDefaultAsync(ec => ec.Id != id && ec.CaseNumber == enforcementCase.CaseNumber);
        
        if (duplicate != null)
        {
            throw new InvalidOperationException($"Исполнительное производство с номером '{enforcementCase.CaseNumber}' уже существует");
        }

        existing.DebtorId = enforcementCase.DebtorId;
        existing.BailiffId = enforcementCase.BailiffId;
        existing.CaseNumber = enforcementCase.CaseNumber;
        existing.CaseDate = enforcementCase.CaseDate;
        existing.DebtAmount = enforcementCase.DebtAmount;
        existing.Status = enforcementCase.Status;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var enforcementCase = await _context.EnforcementCases
            .Include(ec => ec.EnforcementActions)
            .FirstOrDefaultAsync(ec => ec.Id == id);
        if (enforcementCase == null) return false;

        if (enforcementCase.EnforcementActions.Any())
        {
            throw new InvalidOperationException("Нельзя удалить исполнительное производство, у которого есть исполнительные действия");
        }

        _context.EnforcementCases.Remove(enforcementCase);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<EnforcementCase>> SearchAsync(string searchTerm)
    {
        return await _context.EnforcementCases
            .Include(ec => ec.Debtor)
            .Include(ec => ec.Bailiff)
            .Where(ec => ec.CaseNumber.Contains(searchTerm) ||
                        (ec.Status != null && ec.Status.Contains(searchTerm)) ||
                        (ec.Debtor != null && ec.Debtor.FullName.Contains(searchTerm)) ||
                        (ec.Bailiff != null && ec.Bailiff.Name.Contains(searchTerm)))
            .ToListAsync();
    }
}

