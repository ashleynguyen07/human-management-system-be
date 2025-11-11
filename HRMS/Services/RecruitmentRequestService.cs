using HRMS.DTOs;
using HRMS.Model1s;
using HRMS.Repositories;

namespace HRMS.Services
{
    public class RecruitmentRequestService : IRecruitmentRequestService
    {
        private readonly IRecruitmentRequestRepository _repository;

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
    }
}