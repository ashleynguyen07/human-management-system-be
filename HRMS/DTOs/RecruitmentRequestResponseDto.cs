using HRMS.Enums;

namespace HRMS.DTOs;

public class RecruitmentRequestResponseDto
{
    public int Id { get; set; }
    public string Position { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public int Number { get; set; }
    public string Skills { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public TrackingProgressStatus TrackingProgressStatus { get; set; }
}