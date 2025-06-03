using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProPet.Data
{
    public interface IVeterinarianRepository
    {
        Task<IEnumerable<Veterinarian>> GetAllAsync();
        Task<Veterinarian> GetAsync(int id);
        Task<Veterinarian> CreateAsync(Veterinarian veterinarian);
        Task<Veterinarian> UpdateAsync(Veterinarian veterinarian);
        Task<bool> DeleteAsync(int id);
    }
}
