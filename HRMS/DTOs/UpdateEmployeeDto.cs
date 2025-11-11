using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS.DTOs
{
    public class UpdateEmployeeDto
    {
        // --- User Fields ---
        // Email có thể được phép cập nhật
        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        // --- Employee Fields ---
        public int? DepartmentId { get; set; }

        public DateOnly? HireDate { get; set; }

        // Ngày nghỉ việc (có thể null)
        public DateOnly? TerminationDate { get; set; }

        [Range(0, (double)decimal.MaxValue)]
        public decimal? Salary { get; set; }

        public int? ManagerId { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? EmergencyContactName { get; set; }

        [StringLength(20)]
        public string? EmergencyContactPhone { get; set; }

        // Có thể thêm trường này để vô hiệu hóa tài khoản
        public bool? IsActive { get; set; }
    }
}