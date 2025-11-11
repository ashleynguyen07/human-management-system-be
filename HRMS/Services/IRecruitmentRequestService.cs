using HRMS.DTOs;

namespace HRMS.Services
{
    public interface IRecruitmentRequestService
    {
        Task<IEnumerable<RecruitmentRequestDto>> GetAllRequestsAsync();
        Task<RecruitmentRequestDto?> GetRequestByIdAsync(int id);
    }
}