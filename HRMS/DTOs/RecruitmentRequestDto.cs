using System.ComponentModel.DataAnnotations;
using HRMS.Enums;

namespace HRMS.DTOs;

public class RecruitmentRequestDto
{
    public int? Id { get; set; }



    public int? NumberOfPositions { get; set; }

    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    
    public TrackingProgressStatus? TrackingProgressStatus { get; set; }
    public DateTime? CreatedAt { get; set; }
    [Required(ErrorMessage = "Recruitment request title is required")]
    [StringLength(255, ErrorMessage = "Recruitment request title cannot be longer than 255 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Recruitment request position is required")]
    [StringLength(255, ErrorMessage = "Recruitment request position cannot be longer than 255 characters")]
    public string Position { get; set; } = string.Empty;

    [Required(ErrorMessage = "Recruitment request level is required")]
    [StringLength(255, ErrorMessage = "Recruitment request level cannot be longer than 255 characters")]
    public string Level { get; set; } = string.Empty;

    [Required(ErrorMessage = "Recruitment request number of positions is required")]
    public int Number { get; set; }

    [Required(ErrorMessage = "Recruitment request skills is required")]
    public string Skills { get; set; } = string.Empty;

    [Required(ErrorMessage = "Recruitment request experience is required")]
    [StringLength(255, ErrorMessage = "Recruitment request level cannot be longer than 255 characters")]
    public string Experience { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Recruitment request tracking status is required")]
    public RecruitmentRequestStatus Status { get; set; }
}