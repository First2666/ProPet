using ProPet.Data;


public interface IOwnerRepository
{
    Task<Owner> CreateOwnerAsync(Owner owner);
    Task<Owner> UpdateOwnerAsync(Owner owner);
    Task<bool> DeleteOwnerAsync(int id);
    Task<Owner> GetOwnerByIdAsync(int id);
    Task<IEnumerable<Owner>> GetAllOwnersAsync();
}
