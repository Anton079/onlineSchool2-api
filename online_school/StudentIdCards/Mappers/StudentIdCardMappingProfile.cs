using AutoMapper;
using online_school.StudentIdCards.Dto;
using online_school.StudentIdCards.Models;

namespace online_school.StudentIdCards.Mappers
{
    public class StudentIdCardMappingProfile : Profile
    {
        public StudentIdCardMappingProfile()
        {
            // Create
            CreateMap<StudentIdCardRequest, StudetIdCard>()
                .ForMember(dest => dest.StundetId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.CardNumber, opt => opt.MapFrom(src => src.CardNumber));

            // Update
            CreateMap<StudentIdCardUpdateRequest, StudetIdCard>()
                .ForMember(dest => dest.StundetId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.CardNumber, opt => opt.MapFrom(src => src.CardNumber))
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // Response
            CreateMap<StudetIdCard, StudentIdCardResponse>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StundetId))
                .ForMember(dest => dest.CardNumber, opt => opt.MapFrom(src => src.CardNumber));
        }
    }
}
