namespace ProPet.Repository.IRepository
{
    public interface IPetHealthCheckupRepository
    {
        Task<IEnumerable<PetHealthCheckup>> GetAllAsync();
        Task<PetHealthCheckup> GetByIdAsync(int id);
        Task<bool> UpsertAsync(PetHealthCheckup entity);
        Task<bool> DeleteAsync(int id);
    }

}
