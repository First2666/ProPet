using Microsoft.EntityFrameworkCore;
using ProPet.Data;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _db;

    public DepartmentRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Department> CreateAsync(Department department)
    {
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();
        return department;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null) return false;

        _db.Departments.Remove(department);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _db.Departments.ToListAsync();
    }

    public async Task<Department> GetAsync(int id)
    {
        return await _db.Departments.FindAsync(id) ?? new Department();
    }

    public async Task<Department> UpdateAsync(Department department)
    {
        var existing = await _db.Departments.FindAsync(department.Id);
        if (existing == null) return department;

        existing.Name = department.Name;
        await _db.SaveChangesAsync();
        return existing;
    }
}
