using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

namespace Bailiffs.Application.Services;

public class EnforcementActionService : IEnforcementActionService
{
    private readonly ApplicationContext _context;

    public EnforcementActionService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EnforcementAction>> GetAllAsync()
    {
        return await _context.EnforcementActions
            .Include(ea => ea.Case)
            .ToListAsync();
    }

    public async Task<EnforcementAction?> GetByIdAsync(int id)
    {
        return await _context.EnforcementActions
            .Include(ea => ea.Case)
            .FirstOrDefaultAsync(ea => ea.Id == id);
    }

    public async Task<EnforcementAction> CreateAsync(EnforcementAction enforcementAction)
    {
        var enforcementCase = await _context.EnforcementCases.FindAsync(enforcementAction.CaseId);
        if (enforcementCase == null)
        {
            throw new InvalidOperationException("Исполнительное производство не найдено");
        }

        _context.EnforcementActions.Add(enforcementAction);
        await _context.SaveChangesAsync();
        return enforcementAction;
    }

    public async Task<EnforcementAction?> UpdateAsync(int id, EnforcementAction enforcementAction)
    {
        var existing = await _context.EnforcementActions.FindAsync(id);
        if (existing == null) return null;

        if (existing.CaseId != enforcementAction.CaseId)
        {
            var enforcementCase = await _context.EnforcementCases.FindAsync(enforcementAction.CaseId);
            if (enforcementCase == null)
            {
                throw new InvalidOperationException("Исполнительное производство не найдено");
            }
        }

        existing.CaseId = enforcementAction.CaseId;
        existing.ActionDate = enforcementAction.ActionDate;
        existing.ActionType = enforcementAction.ActionType;
        existing.Description = enforcementAction.Description;
        existing.Result = enforcementAction.Result;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var enforcementAction = await _context.EnforcementActions.FindAsync(id);
        if (enforcementAction == null) return false;

        _context.EnforcementActions.Remove(enforcementAction);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<EnforcementAction>> SearchAsync(string searchTerm)
    {
        return await _context.EnforcementActions
            .Include(ea => ea.Case)
            .Where(ea => ea.ActionType.Contains(searchTerm) ||
                        (ea.Description != null && ea.Description.Contains(searchTerm)) ||
                        (ea.Result != null && ea.Result.Contains(searchTerm)) ||
                        (ea.Case != null && ea.Case.CaseNumber.Contains(searchTerm)))
            .ToListAsync();
    }
}

