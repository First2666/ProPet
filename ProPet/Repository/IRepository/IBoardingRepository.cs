using ProPet.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBoardingRepository
{
    Task<IEnumerable<Boarding>> GetAllAsync();
    Task<Boarding?> GetAsync(int id);
    Task<Boarding> CreateAsync(Boarding boarding);
    Task<Boarding> UpdateAsync(Boarding boarding);
    Task<bool> DeleteAsync(int id);
}
