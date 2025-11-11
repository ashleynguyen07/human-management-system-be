using HRMS.Model1s;

namespace HRMS.Repositories
{
    public interface IRecruitmentRequestRepository
    {
        Task<IEnumerable<RecruitmentRequest>> GetAllAsync();
        Task<RecruitmentRequest?> GetByIdAsync(int id);
        
    }
}