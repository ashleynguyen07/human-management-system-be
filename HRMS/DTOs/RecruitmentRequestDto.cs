using System;

namespace HRMS.DTOs
{
    public class RecruitmentRequestDto
    {
        public int Id { get; set; }


        public string Title { get; set; } = string.Empty; 

        public string? Position { get; set; }
        public string? Level { get; set; }
        public int? NumberOfPositions { get; set; }
        public string? Skills { get; set; }
        public string? Experience { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Status { get; set; }
        public string? TrackingProgressStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}