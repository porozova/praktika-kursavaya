using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

namespace Bailiffs.Application.Services;

public class BailiffService : IBailiffService
{
    private readonly ApplicationContext _context;

    public BailiffService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Bailiff>> GetAllAsync()
    {
        return await _context.Bailiffs.ToListAsync();
    }

    public async Task<Bailiff?> GetByIdAsync(int id)
    {
        return await _context.Bailiffs.FindAsync(id);
    }

    public async Task<Bailiff> CreateAsync(Bailiff bailiff)
    {
        var duplicate = await _context.Bailiffs
            .FirstOrDefaultAsync(b => b.Name == bailiff.Name);
        
        if (duplicate != null)
        {
            throw new InvalidOperationException($"Судебный пристав с именем '{bailiff.Name}' уже существует");
        }

        _context.Bailiffs.Add(bailiff);
        await _context.SaveChangesAsync();
        return bailiff;
    }

    public async Task<Bailiff?> UpdateAsync(int id, Bailiff bailiff)
    {
        var existing = await _context.Bailiffs.FindAsync(id);
        if (existing == null) return null;

        var duplicate = await _context.Bailiffs
            .FirstOrDefaultAsync(b => b.Id != id && b.Name == bailiff.Name);
        
        if (duplicate != null)
        {
            throw new InvalidOperationException($"Судебный пристав с именем '{bailiff.Name}' уже существует");
        }

        existing.Name = bailiff.Name;
        existing.Rank = bailiff.Rank;
        existing.Department = bailiff.Department;
        existing.IsActive = bailiff.IsActive;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var bailiff = await _context.Bailiffs
            .Include(b => b.EnforcementCases)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (bailiff == null) return false;

        if (bailiff.EnforcementCases.Any())
        {
            throw new InvalidOperationException("Нельзя удалить судебного пристава, у которого есть исполнительные производства");
        }

        _context.Bailiffs.Remove(bailiff);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Bailiff>> SearchAsync(string searchTerm)
    {
        return await _context.Bailiffs
            .Where(b => b.Name.Contains(searchTerm) ||
                       (b.Rank != null && b.Rank.Contains(searchTerm)) ||
                       (b.Department != null && b.Department.Contains(searchTerm)))
            .ToListAsync();
    }
}

