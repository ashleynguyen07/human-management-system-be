using HRMS.Model1s;

namespace HRMS.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();

    Task<Employee?> GetByIdReadOnlyAsync(int id);
    Task<IEnumerable<Employee>> GetByDepartmentIdAsync(int departmentId);
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);

    Task<Employee?> GetByIdTrackingAsync(int id);
}