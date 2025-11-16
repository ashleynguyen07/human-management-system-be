using HRMS.DTOs;
using HRMS.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecruitmentPlansController(IRecruitmentPlanService recruitmentPlanService) : ControllerBase
{
    // GET: api/recruitmentplans
    [HttpGet]
    public ActionResult<IEnumerable<RecruitmentPlanResponseDto>> GetAll([FromQuery] RecruitmentPlanQueryParams qp)
    {
        var list = recruitmentPlanService.GetList(qp ?? new RecruitmentPlanQueryParams());
        return Ok(list);
    }

    // GET: api/recruitmentplans/5
    [HttpGet("{id:int}")]
    public ActionResult<RecruitmentPlanResponseDto> Get(int id)
    {
        var plan = recruitmentPlanService.Get(id);
        if (plan == null) return NotFound();
        return Ok(plan);
    }

    // POST: api/recruitmentplans
    [HttpPost]
    public ActionResult<RecruitmentPlanResponseDto> Create([FromBody] CreateRecruitmentPlanDto dto)
    {
        var created = recruitmentPlanService.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}
