using HRMS.DTOs;
using HRMS.Model1s;
using HRMS.Repositories;

﻿using AutoMapper;

using HRMS.Enums;

namespace HRMS.Services;
    public class RecruitmentRequestService(IRequestRecruitmentRepository repository, IMapper mapper)
    : IRecruitmentRequestService
{
        public RecruitmentRequestService(IRecruitmentRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RecruitmentRequestDto>> GetAllRequestsAsync()
        {
            var requests = await _repository.GetAllAsync();
            // Dùng LINQ .Select() để biến đổi (map)
            return requests.Select(MapToDto);
        }

        public async Task<RecruitmentRequestDto?> GetRequestByIdAsync(int id)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request == null)
            {
                return null;
            }
            return MapToDto(request);
        }

        // Hàm helper private để map Entity sang DTO
        private static RecruitmentRequestDto MapToDto(RecruitmentRequest request)
        {
            return new RecruitmentRequestDto
            {
                Id = request.Id,
                Title = request.Title,
                Position = request.Position,
                Level = request.Level,
                NumberOfPositions = request.NumberOfPositions,
                Skills = request.Skills,
                Experience = request.Experience,
                DepartmentId = request.DepartmentId,
                // Lấy tên Department từ đối tượng Department đã được Include
                DepartmentName = request.Department?.Name,
                Status = request.Status,
                TrackingProgressStatus = request.TrackingProgressStatus,
                CreatedAt = request.CreatedAt
            };
        }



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