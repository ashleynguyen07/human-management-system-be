using HRMS.DTOs;
using HRMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecruitmentRequestController : ControllerBase
    {
        private readonly IRecruitmentRequestService _service;
        private readonly ILogger<RecruitmentRequestController> _logger;

        public RecruitmentRequestController(IRecruitmentRequestService service, ILogger<RecruitmentRequestController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all recruitment requests with OData support (UC-14)
        /// Supports: $filter, $orderby, $top, $skip, $count, $select, $expand
        /// </summary>
        [HttpGet]
        [EnableQuery(MaxTop = 100, AllowedQueryOptions = AllowedQueryOptions.All)]
        public async Task<ActionResult<IEnumerable<RecruitmentRequestDto>>> GetAllRequests()
        {
            try
            {
                var requests = await _service.GetAllRequestsAsync();
                // Chúng ta đã đăng ký DTO này với OData trong Program.cs
                return Ok(requests.AsQueryable());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all recruitment requests");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        /// <summary>
        /// Get recruitment request by ID (UC-15)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<RecruitmentRequestDto>> GetRequestById(int id)
        {
            try
            {
                var request = await _service.GetRequestByIdAsync(id);
                if (request == null)
                {
                    _logger.LogWarning("Recruitment request with ID {Id} not found.", id);
                    return NotFound(new { message = $"Request with ID {id} not found." });
                }
                return Ok(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting recruitment request with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }
    }
}