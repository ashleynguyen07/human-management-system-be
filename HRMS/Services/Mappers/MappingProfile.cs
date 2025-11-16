using AutoMapper;
using HRMS.DTOs;
using HRMS.Model1s;

namespace HRMS.Services.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RecruitmentRequestDto, RecruitmentRequest>();
        CreateMap<RecruitmentRequest, RecruitmentRequestResponseDto>();
    }
    
}