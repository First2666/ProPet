using Microsoft.EntityFrameworkCore;
using ProPet.Data;

public class CaretakerRepository : ICaretakerRepository
{
    private readonly ApplicationDbContext _context;

    public CaretakerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Caretaker>> GetAllAsync()
    {
        return await _context.Caretakers.ToListAsync();
    }

    public async Task<Caretaker> GetByIdAsync(int id)
    {
        return await _context.Caretakers.FindAsync(id);
    }

    public async Task AddAsync(Caretaker caretaker)
    {
        _context.Caretakers.Add(caretaker);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Caretaker caretaker)
    {
        _context.Caretakers.Update(caretaker);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var caretaker = await GetByIdAsync(id);
        if (caretaker != null)
        {
            _context.Caretakers.Remove(caretaker);
            await _context.SaveChangesAsync();
        }
    }
}
