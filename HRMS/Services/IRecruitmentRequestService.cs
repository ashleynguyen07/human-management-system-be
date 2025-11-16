using HRMS.DTOs;

namespace HRMS.Services;
    public interface IRecruitmentRequestService
    {
        Task<IEnumerable<RecruitmentRequestDto>> GetAllRequestsAsync();
        Task<RecruitmentRequestDto?> GetRequestByIdAsync(int id);
  
    List<RecruitmentRequestResponseDto> GetAll();
    RecruitmentRequestResponseDto Get(int id);
    void Create(RecruitmentRequestDto dto);
    void Update(int id, RecruitmentRequestDto dto);
    void Delete(int id);
}