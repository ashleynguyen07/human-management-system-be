using System.Collections.Generic;
using HRMS.Model1s;

namespace HRMS.Repositories;

public interface IRecruitmentPlanRepository
{
    List<RecruitmentPlan> GetList(string? title, int? page, int? pageSize);
    RecruitmentPlan? GetById(int id);
    void Create(RecruitmentPlan recruitmentPlan);
}
