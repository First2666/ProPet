using Microsoft.EntityFrameworkCore;
using ProPet.Data;
using ProPet.Repository.IRepository;

namespace ProPet.Repository
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly ApplicationDbContext _db;

        public ServiceRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Service> CreateAsync(Service service)
        {
            _db.Services.Add(service);
            await _db.SaveChangesAsync();
            return service;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var service = await _db.Services.FindAsync(id);
            if (service == null) return false;

            _db.Services.Remove(service);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Service>> GetAllAsync()
        {
            return await _db.Services.ToListAsync();
        }

        public async Task<Service> GetAsync(int id)
        {
            return await _db.Services.FindAsync(id) ?? new Service();
        }

        public async Task<Service> UpdateAsync(Service service)
        {
            var existing = await _db.Services.FindAsync(service.Id);
            if (existing == null) return service;

            existing.Name = service.Name;
            await _db.SaveChangesAsync();
            return existing;
        }
    }
}
