using Microsoft.EntityFrameworkCore;
using ProPet.Data;

namespace YourNamespace.Repository
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly ApplicationDbContext _db;

        public OwnerRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Owner> CreateOwnerAsync(Owner owner)
        {
            await _db.Owners.AddAsync(owner);
            await _db.SaveChangesAsync();
            return owner;
        }

        public async Task<bool> DeleteOwnerAsync(int id)
        {
            var owner = await _db.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == id);
            if (owner != null)
            {
                // ถ้ามี logic ลบ Pets หรือเชื่อมโยงอื่น ๆ ให้ทำที่นี่ (ถ้าจำเป็น)
                _db.Owners.Remove(owner);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        public async Task<IEnumerable<Owner>> GetAllOwnersAsync()
        {
            return await _db.Owners.Include(o => o.Pets).ToListAsync();
        }

        public async Task<Owner> GetOwnerByIdAsync(int id)
        {
            return await _db.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == id) ?? new Owner();
        }

        public async Task<Owner> UpdateOwnerAsync(Owner owner)
        {
            var ownerFromDb = await _db.Owners.FirstOrDefaultAsync(o => o.Id == owner.Id);
            if (ownerFromDb != null)
            {
                ownerFromDb.FullName = owner.FullName;
                ownerFromDb.PhoneNumber = owner.PhoneNumber;
                ownerFromDb.Email = owner.Email;

                _db.Owners.Update(ownerFromDb);
                await _db.SaveChangesAsync();
                return ownerFromDb;
            }
            return owner;
        }
    }
}
