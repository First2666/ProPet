// ITreatmentRepository.cs
public interface ITreatmentRepository
{
    Task<List<Treatment>> GetAllAsync();
    Task<Treatment?> GetAsync(int id);
    Task CreateAsync(Treatment treatment);
    Task UpdateAsync(Treatment treatment);
    Task DeleteAsync(int id);

}
