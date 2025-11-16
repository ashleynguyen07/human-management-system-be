using System;
using System.Collections.Generic;
using System.Linq;
using HRMS.DTOs;
using HRMS.Model1s;
using HRMS.Repositories;

namespace HRMS.Services;

public class RecruitmentPlanService : IRecruitmentPlanService
{
    private readonly IRecruitmentPlanRepository _repo;

    public RecruitmentPlanService(IRecruitmentPlanRepository repo)
    {
        _repo = repo;
    }

    public List<RecruitmentPlanResponseDto> GetList(RecruitmentPlanQueryParams qp)
    {
        var entities = _repo.GetList(qp?.Title, qp?.Page, qp?.PageSize);
        return entities.Select(MapToResponse).ToList();
    }

    public RecruitmentPlanResponseDto? Get(int id)
    {
        var e = _repo.GetById(id);
        if (e == null) return null;
        return MapToResponse(e);
    }

    public RecruitmentPlanResponseDto Create(CreateRecruitmentPlanDto dto)
    {
        var entity = new RecruitmentPlan
        {
            Title = dto.Title,
            Position = dto.Position,
            Level = dto.Level,
            NumberOfPositions = dto.NumberOfPositions,
            Skills = dto.Skills,
            Experience = dto.Experience,
            JobPostDetails = dto.JobPostDetails,
            SalaryRangeMin = dto.SalaryRangeMin,
            SalaryRangeMax = dto.SalaryRangeMax,
            Status = "Draft",
            CreatedAt = DateTime.Now
        };

        _repo.Create(entity);
        return MapToResponse(entity);
    }

    private static RecruitmentPlanResponseDto MapToResponse(RecruitmentPlan p)
        => new RecruitmentPlanResponseDto
        {
            Id = p.Id,
            Title = p.Title,
            Position = p.Position,
            Level = p.Level,
            NumberOfPositions = p.NumberOfPositions,
            Skills = p.Skills,
            Experience = p.Experience,
            JobPostDetails = p.JobPostDetails,
            SalaryRangeMin = p.SalaryRangeMin,
            SalaryRangeMax = p.SalaryRangeMax,
            Status = p.Status,
            TrackingProgressStatus = p.TrackingProgressStatus,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
}
