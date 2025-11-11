using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS.DTOs
{
    public class CreateEmployeeDto
    {
      
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [Required]
        public int? DepartmentId { get; set; }

        [Required]
        public DateOnly? HireDate { get; set; }

        [Range(0, (double)decimal.MaxValue)]
        public decimal? Salary { get; set; }

        public int? ManagerId { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? EmergencyContactName { get; set; }

        [StringLength(20)]
        public string? EmergencyContactPhone { get; set; }
    }
}