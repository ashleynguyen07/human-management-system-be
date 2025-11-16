using System;
using System.Collections.Generic;

namespace HRMS.DTOs;

public record CreateRecruitmentPlanDto
{
    public string Title { get; init; }
    public string? Position { get; init; }
    public string? Level { get; init; }
    public int? NumberOfPositions { get; init; }
    public string? Skills { get; init; }
    public string? Experience { get; init; }
    public string? JobPostDetails { get; init; }
    public decimal? SalaryRangeMin { get; init; }
    public decimal? SalaryRangeMax { get; init; }
}

public record RecruitmentPlanResponseDto
{
    public int Id { get; init; }
    public string Title { get; init; }
    public string? Position { get; init; }
    public string? Level { get; init; }
    public int? NumberOfPositions { get; init; }
    public string? Skills { get; init; }
    public string? Experience { get; init; }
    public string? JobPostDetails { get; init; }
    public decimal? SalaryRangeMin { get; init; }
    public decimal? SalaryRangeMax { get; init; }
    public string? Status { get; init; }
    public string? TrackingProgressStatus { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record RecruitmentPlanQueryParams
{
    public string? Title { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}
