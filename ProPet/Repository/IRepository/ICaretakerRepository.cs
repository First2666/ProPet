public interface ICaretakerRepository
{
    Task<IEnumerable<Caretaker>> GetAllAsync();
    Task<Caretaker> GetByIdAsync(int id);
    Task AddAsync(Caretaker caretaker);
    Task UpdateAsync(Caretaker caretaker);
    Task DeleteAsync(int id);
}
