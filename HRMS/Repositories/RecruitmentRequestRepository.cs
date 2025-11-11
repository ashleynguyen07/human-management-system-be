using HRMS.Model1s;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Repositories
{
    public class RecruitmentRequestRepository : IRecruitmentRequestRepository
    {
        private readonly HrmsContext _context;

        public RecruitmentRequestRepository(HrmsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RecruitmentRequest>> GetAllAsync()
        {
            // Include(r => r.Department) để lấy thông tin phòng ban
            return await _context.RecruitmentRequests
                .Include(r => r.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<RecruitmentRequest?> GetByIdAsync(int id)
        {
            return await _context.RecruitmentRequests
                .Include(r => r.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}