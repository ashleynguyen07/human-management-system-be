using HRMS.Model1s;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Repositories;

public class RequestRecruitmentRepository : IRequestRecruitmentRepository
{
    public async Task<IEnumerable<RecruitmentRequest>> GetAllAsync()
    {
        using var context = new HrmsContext();
        // Include(r => r.Department) để lấy thông tin phòng ban
        return await context.RecruitmentRequests
            .Include(r => r.Department)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<RecruitmentRequest?> GetByIdAsync(int id)
    {
        using var context = new HrmsContext();
        return await context.RecruitmentRequests
            .Include(r => r.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }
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