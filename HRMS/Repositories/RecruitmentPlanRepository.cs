using System.Collections.Generic;
using System.Linq;
using HRMS.Model1s;

namespace HRMS.Repositories;

public class RecruitmentPlanRepository : IRecruitmentPlanRepository
{
    private readonly HrmsContext _context;

    public RecruitmentPlanRepository(HrmsContext context)
    {
        _context = context;
    }

    public List<RecruitmentPlan> GetList(string? title, int? page, int? pageSize)
    {
        var q = _context.RecruitmentPlans.AsQueryable();
        if (!string.IsNullOrWhiteSpace(title))
            q = q.Where(rp => rp.Title.Contains(title));

        if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
            q = q.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);

        return q.ToList();
    }

    public RecruitmentPlan? GetById(int id)
    {
        return _context.RecruitmentPlans.Find(id);
    }

    public void Create(RecruitmentPlan recruitmentPlan)
    {
        _context.RecruitmentPlans.Add(recruitmentPlan);
        _context.SaveChanges();
    }
}
