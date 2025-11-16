using System.Collections.Generic;
using HRMS.DTOs;

namespace HRMS.Services;

public interface IRecruitmentPlanService
{
    List<RecruitmentPlanResponseDto> GetList(RecruitmentPlanQueryParams qp);
    RecruitmentPlanResponseDto? Get(int id);
    RecruitmentPlanResponseDto Create(CreateRecruitmentPlanDto dto);
}
