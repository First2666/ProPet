// TreatmentRepository.cs
using Microsoft.EntityFrameworkCore;
using ProPet.Data;

public class TreatmentRepository : ITreatmentRepository
{
    private readonly ApplicationDbContext _context;

    public TreatmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Treatment>> GetAllAsync()
    {
        return await _context.Treatments
            .Include(t => t.Pet)
            .Include(t => t.Veterinarian)
            .ToListAsync();
    }

    public async Task<Treatment?> GetAsync(int id)
    {
        return await _context.Treatments
            .Include(t => t.Pet)
            .Include(t => t.Veterinarian)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task CreateAsync(Treatment treatment)
    {
        _context.Treatments.Add(treatment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Treatment treatment)
    {
        _context.Treatments.Update(treatment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var treatment = await _context.Treatments.FindAsync(id);
        if (treatment != null)
        {
            _context.Treatments.Remove(treatment);
            await _context.SaveChangesAsync();
        }
    }

}
