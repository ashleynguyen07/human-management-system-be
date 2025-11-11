using HRMS.DTOs;
using HRMS.Model1s;
using HRMS.Repositories;
using BCrypt.Net;

namespace HRMS.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto)
    {
        var employee = await _employeeRepository.GetByIdTrackingAsync(id);

        if (employee == null)
        {
            return null;
        }

        var user = employee.IdNavigation;

        user.Email = updateDto.Email ?? user.Email;
        user.FirstName = updateDto.FirstName ?? user.FirstName;
        user.LastName = updateDto.LastName ?? user.LastName;
        user.PhoneNumber = updateDto.PhoneNumber ?? user.PhoneNumber;
        user.DateOfBirth = updateDto.DateOfBirth ?? user.DateOfBirth;
        user.IsActive = updateDto.IsActive ?? user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        employee.DepartmentId = updateDto.DepartmentId ?? employee.DepartmentId;
        employee.HireDate = updateDto.HireDate ?? employee.HireDate;
        employee.TerminationDate = updateDto.TerminationDate ?? employee.TerminationDate;
        employee.Salary = updateDto.Salary ?? employee.Salary;
        employee.ManagerId = updateDto.ManagerId ?? employee.ManagerId;
        employee.Address = updateDto.Address ?? employee.Address;
        employee.EmergencyContactName = updateDto.EmergencyContactName ?? employee.EmergencyContactName;
        employee.EmergencyContactPhone = updateDto.EmergencyContactPhone ?? employee.EmergencyContactPhone;
        employee.UpdatedAt = DateTime.UtcNow;

        await _employeeRepository.UpdateAsync(employee);

        return MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto)
    {
        var newUser = new User
        {
            Username = createDto.Username,
            Email = createDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password),
            FirstName = createDto.FirstName,
            LastName = createDto.LastName,
            PhoneNumber = createDto.PhoneNumber,
            DateOfBirth = createDto.DateOfBirth,
            Role = "Employee",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        var newEmployee = new Employee
        {
            DepartmentId = createDto.DepartmentId,
            HireDate = createDto.HireDate,
            Salary = createDto.Salary,
            ManagerId = createDto.ManagerId,
            Address = createDto.Address,
            EmergencyContactName = createDto.EmergencyContactName,
            EmergencyContactPhone = createDto.EmergencyContactPhone,
            CreatedAt = DateTime.UtcNow,
            IdNavigation = newUser
        };
        await _employeeRepository.AddAsync(newEmployee);
        return MapToDto(newEmployee);
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return employees.Select(MapToDto);
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdReadOnlyAsync(id);
        return employee == null ? null : MapToDto(employee);
    }

    public async Task<IEnumerable<EmployeeDto>> GetEmployeesByDepartmentIdAsync(int departmentId)
    {
        var employees = await _employeeRepository.GetByDepartmentIdAsync(departmentId);
        return employees.Select(MapToDto);
    }

    // --- HÀM ĐÃ SỬA ---
    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.IdNavigation?.FirstName,
            LastName = employee.IdNavigation?.LastName,
            Email = employee.IdNavigation?.Email,
            PhoneNumber = employee.IdNavigation?.PhoneNumber,

            DateOfBirth = employee.IdNavigation?.DateOfBirth,

            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name,
            HireDate = employee.HireDate,
            TerminationDate = employee.TerminationDate,
            Salary = employee.Salary,
            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager != null
                ? $"{employee.Manager.FirstName} {employee.Manager.LastName}"
                : null,
            Address = employee.Address,
            IsActive = employee.IdNavigation?.IsActive,

            EmergencyContactName = employee.EmergencyContactName,
            EmergencyContactPhone = employee.EmergencyContactPhone
        };
    }
}