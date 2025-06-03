using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProPet.Data
{
    public class VeterinarianRepository : IVeterinarianRepository
    {
        private readonly ApplicationDbContext _db;

        public VeterinarianRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Veterinarian> CreateAsync(Veterinarian veterinarian)
        {
            await _db.Veterinarians.AddAsync(veterinarian);
            await _db.SaveChangesAsync();
            return veterinarian;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var vet = await _db.Veterinarians.FindAsync(id);
            if (vet == null) return false;

            _db.Veterinarians.Remove(vet);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Veterinarian>> GetAllAsync()
        {
            return await _db.Veterinarians
                .Include(v => v.Department)
                .ToListAsync();
        }

        public async Task<Veterinarian> GetAsync(int id)
        {
            return await _db.Veterinarians
                .Include(v => v.Department)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Veterinarian> UpdateAsync(Veterinarian veterinarian)
        {
            var vetFromDb = await _db.Veterinarians.FindAsync(veterinarian.Id);
            if (vetFromDb == null) return veterinarian;

            vetFromDb.FullName = veterinarian.FullName;
            vetFromDb.PhoneNumber = veterinarian.PhoneNumber;
            vetFromDb.DepartmentId = veterinarian.DepartmentId;

            _db.Veterinarians.Update(vetFromDb);
            await _db.SaveChangesAsync();

            return vetFromDb;
        }
    }
}
