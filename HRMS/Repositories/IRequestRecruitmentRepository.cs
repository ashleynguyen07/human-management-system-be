using HRMS.Model1s;

namespace HRMS.Repositories;

public interface IRequestRecruitmentRepository
{
    List<RecruitmentRequest> GetAll();
    RecruitmentRequest? GetById(int id);
    void Create(RecruitmentRequest recruitmentRequest);
    void Update(RecruitmentRequest recruitmentRequest);
    void Delete(RecruitmentRequest recruitmentRequest);
}