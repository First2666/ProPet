using Microsoft.EntityFrameworkCore;
using ProPet.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BoardingRepository : IBoardingRepository
{
    private readonly ApplicationDbContext _context;

    public BoardingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Boarding>> GetAllAsync()
    {
        return await _context.Boardings
            .Include(b => b.Pet)
                .ThenInclude(p => p.Owner)
            .Include(b => b.Caretaker)
            .ToListAsync();
    }

    public async Task<Boarding?> GetAsync(int id)
    {
        return await _context.Boardings
            .Include(b => b.Pet)
                .ThenInclude(p => p.Owner)
            .Include(b => b.Caretaker)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Boarding> CreateAsync(Boarding boarding)
    {
        _context.Boardings.Add(boarding);
        await _context.SaveChangesAsync();
        return boarding;
    }

    public async Task<Boarding> UpdateAsync(Boarding boarding)
    {
        _context.Boardings.Update(boarding);
        await _context.SaveChangesAsync();
        return boarding;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var boarding = await _context.Boardings.FindAsync(id);
        if (boarding == null) return false;

        _context.Boardings.Remove(boarding);
        await _context.SaveChangesAsync();
        return true;
    }
}
