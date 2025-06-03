using Microsoft.EntityFrameworkCore;
using ProPet.Data; // ชื่อ namespace ที่เก็บ class Pet
using System.Collections.Generic;
using System.Threading.Tasks;

public class PetRepository : IPetRepository
{
    private readonly ApplicationDbContext _dbContext;

    public PetRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Pet>> GetAllPetsAsync()
    {
        return await _dbContext.Pets
            .Include(p => p.Owner) // join owner เพื่อให้ดึงชื่อเจ้าของได้
            .ToListAsync();
    }

    public async Task<Pet> GetPetByIdAsync(int id)
    {
        return await _dbContext.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id) ?? new Pet();
    }

    public async Task<Pet> CreatePetAsync(Pet pet)
    {
        await _dbContext.Pets.AddAsync(pet);
        await _dbContext.SaveChangesAsync();
        return pet;
    }

    public async Task<Pet> UpdatePetAsync(Pet pet)
    {
        var petFromDb = await _dbContext.Pets.FindAsync(pet.Id);
        if (petFromDb != null)
        {
            petFromDb.Name = pet.Name;
            petFromDb.Species = pet.Species;
            petFromDb.Breed = pet.Breed;
            petFromDb.Gender = pet.Gender;
            petFromDb.BirthDate = pet.BirthDate;
            petFromDb.OwnerId = pet.OwnerId;
            petFromDb.Weight = pet.Weight;  // เพิ่มตรงนี้

            _dbContext.Pets.Update(petFromDb);
            await _dbContext.SaveChangesAsync();
            return petFromDb;
        }
        return pet;
    }


    public async Task<bool> DeletePetAsync(int id)
    {
        var petFromDb = await _dbContext.Pets.FindAsync(id);
        if (petFromDb != null)
        {
            _dbContext.Pets.Remove(petFromDb);
            var result = await _dbContext.SaveChangesAsync();
            return result > 0;
        }
        return false;
    }
    public async Task<IEnumerable<Pet>> GetAllAsync()
    {
        return await _dbContext.Pets
            .Include(p => p.Owner)
            .ToListAsync();
    }


}
