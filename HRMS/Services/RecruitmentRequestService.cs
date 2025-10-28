using AutoMapper;
using HRMS.DTOs;
using HRMS.Enums;
using HRMS.Model1s;
using HRMS.Repositories;

namespace HRMS.Services;

public class RecruitmentRequestService(IRequestRecruitmentRepository repository, IMapper mapper)
    : IRecruitmentRequestService
{
    public List<RecruitmentRequestResponseDto> GetAll()
    {
        var recruitmentRequests = repository.GetAll();
        return mapper.Map<List<RecruitmentRequestResponseDto>>(recruitmentRequests);
    }

    public RecruitmentRequestResponseDto Get(int id)
    {
        var recruitmentRequest = repository.GetById(id);
        return recruitmentRequest == null
            ? throw new KeyNotFoundException("RecruitmentRequest not found with id: " + id)
            : mapper.Map<RecruitmentRequestResponseDto>(recruitmentRequest);
    }

    public void Create(RecruitmentRequestDto dto)
    {
        var recruitmentRequest = mapper.Map<RecruitmentRequest>(dto);
        SetTrackingStatus(dto, recruitmentRequest);
        repository.Create(recruitmentRequest);
    }

    public void Update(int id, RecruitmentRequestDto dto)
    {
        var recruitmentRequest = repository.GetById(id);
        if (recruitmentRequest == null)
        {
            throw new KeyNotFoundException("RecruitmentRequest not found with id: " + id);
        }
        SetTrackingStatus(dto, recruitmentRequest);
        repository.Update(recruitmentRequest);
    }

    public void Delete(int id)
    {
        var recruitmentRequest = repository.GetById(id);
        if (recruitmentRequest == null)
        {
            throw new KeyNotFoundException("RecruitmentRequest not found with id: " + id);
        }

        if (!TrackingProgressStatus.Draft.Equals(recruitmentRequest.TrackingProgressStatus))
        {
            throw new Exception("Cannot delete recruitment request while it is processing.");
        }
        repository.Delete(recruitmentRequest);
    }

    private static void SetTrackingStatus(RecruitmentRequestDto dto, RecruitmentRequest recruitmentRequest)
    {
        recruitmentRequest.TrackingProgressStatus = dto.Status switch
        {
            RecruitmentRequestStatus.Draft => TrackingProgressStatus.Draft,
            RecruitmentRequestStatus.Submit => TrackingProgressStatus.Processing,
            _ => throw new Exception("Unknown RecruitmentRequestStatus: " + dto.Status)
        };
    }
}