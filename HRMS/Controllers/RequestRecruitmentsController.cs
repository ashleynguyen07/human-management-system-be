using HRMS.DTOs;
using HRMS.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestRecruitmentsController(IRecruitmentRequestService recruitmentRequestService) : ControllerBase
{
    // GET
    [HttpGet]
    public ActionResult<IEnumerable<RecruitmentRequestResponseDto>> GetAll()
    {
        var recruitmentRequests = recruitmentRequestService.GetAll();
        return Ok(recruitmentRequests);
    }
    
    // GET
    [HttpGet("{id:int}")]
    public ActionResult<RecruitmentRequestResponseDto> Get(int id)
    {
        var recruitmentRequest = recruitmentRequestService.Get(id);
        return Ok(recruitmentRequest);
    }
    
    // POST
    [HttpPost]
    public IActionResult Create(RecruitmentRequestDto requestDto)
    {
        recruitmentRequestService.Create(requestDto);
        return Ok("Created request recruitment successfully");
    }
    
    // PUT
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, RecruitmentRequestDto requestDto)
    {
        recruitmentRequestService.Update(id, requestDto);
        return Ok("Updated request recruitment successfully");
    }
    
    // DELETE
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        recruitmentRequestService.Delete(id);
        return Ok("Deleted request recruitment successfully");
    }
}