using HRMS.DTOs;

namespace HRMS.Services;

public interface IRecruitmentRequestService
{
    List<RecruitmentRequestResponseDto> GetAll();
    RecruitmentRequestResponseDto Get(int id);
    void Create(RecruitmentRequestDto dto);
    void Update(int id, RecruitmentRequestDto dto);
    void Delete(int id);
}