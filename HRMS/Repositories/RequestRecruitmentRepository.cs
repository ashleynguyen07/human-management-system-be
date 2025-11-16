using HRMS.Model1s;

namespace HRMS.Repositories;

public class RequestRecruitmentRepository : IRequestRecruitmentRepository
{
    public List<RecruitmentRequest> GetAll()
    {
        using var context = new HrmsContext();
        return context.RecruitmentRequests.ToList();
    }

    public RecruitmentRequest? GetById(int id)
    {
        using var context = new HrmsContext();
        return context.RecruitmentRequests.Find(id);
    }

    public void Create(RecruitmentRequest recruitmentRequest)
    {
        using var context = new HrmsContext();
        context.RecruitmentRequests.Add(recruitmentRequest);
        context.SaveChanges();
    }

    public void Update(RecruitmentRequest recruitmentRequest)
    {
        using var context = new HrmsContext();
        context.RecruitmentRequests.Update(recruitmentRequest);
        context.SaveChanges();
    }

    public void Delete(RecruitmentRequest recruitmentRequest)
    {
        using var context = new HrmsContext();
        context.RecruitmentRequests.Remove(recruitmentRequest);
        context.SaveChanges();
    }
}