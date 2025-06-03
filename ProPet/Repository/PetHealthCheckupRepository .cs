using Microsoft.EntityFrameworkCore;
using ProPet.Data;
using ProPet.Repository.IRepository;

public class PetHealthCheckupRepository : IPetHealthCheckupRepository
{
    private readonly ApplicationDbContext _db;

    public PetHealthCheckupRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PetHealthCheckup>> GetAllAsync()
    {
        return await _db.PetHealthCheckups
                        .Include(phc => phc.Pet) // เชื่อมกับสัตว์เลี้ยง
                        .ToListAsync();
    }

    public async Task<PetHealthCheckup> GetByIdAsync(int id)
    {
        return await _db.PetHealthCheckups
                        .Include(phc => phc.Pet)
                        .FirstOrDefaultAsync(phc => phc.Id == id);
    }

    public async Task<bool> UpsertAsync(PetHealthCheckup entity)
    {
        if (entity.Id == 0)
            await _db.PetHealthCheckups.AddAsync(entity);
        else
            _db.PetHealthCheckups.Update(entity);

        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.PetHealthCheckups.FindAsync(id);
        if (entity == null) return false;

        _db.PetHealthCheckups.Remove(entity);
        return await _db.SaveChangesAsync() > 0;
    }
}
