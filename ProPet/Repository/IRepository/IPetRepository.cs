using ProPet.Data;

public interface IPetRepository
{
    Task<IEnumerable<Pet>> GetAllPetsAsync();
    Task<Pet> GetPetByIdAsync(int id);
    Task<Pet> CreatePetAsync(Pet pet);
    Task<Pet> UpdatePetAsync(Pet pet);
    Task<bool> DeletePetAsync(int id);
    Task<IEnumerable<Pet>> GetAllAsync();


}