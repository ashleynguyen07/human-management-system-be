using HRMS.Model1s;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly HrmsContext _context;

    public EmployeeRepository(HrmsContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .Include(e => e.IdNavigation)
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .AsNoTracking()
            .ToListAsync();
    }

    // Đây là hàm GET chỉ đọc (Read-Only)
    public async Task<Employee?> GetByIdReadOnlyAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.IdNavigation)
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .AsNoTracking() // Dùng AsNoTracking cho an toàn
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    // Đây là hàm GET để Update (Tracking)
    public async Task<Employee?> GetByIdTrackingAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.IdNavigation)
            .Include(e => e.Department)
            .Include(e => e.Manager)
            // Không dùng AsNoTracking
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Employee>> GetByDepartmentIdAsync(int departmentId)
    {
        return await _context.Employees
            .Include(e => e.IdNavigation)
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Where(e => e.DepartmentId == departmentId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Entry(employee).State = EntityState.Modified;
        if (employee.IdNavigation != null)
        {
            _context.Entry(employee.IdNavigation).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();
    }
}