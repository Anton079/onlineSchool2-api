using AutoMapper;
using online_school.Enrolments.Dto;
using online_school.Enrolments.Models;

namespace online_school.Enrolments.Mappers
{
    public class EnrolmentMappingProfile : Profile
    {
        public EnrolmentMappingProfile()
        {
            // Create
            CreateMap<EnrolmentRequest, Enrolment>();

            // Response
            CreateMap<Enrolment, EnrolmentResponse>();
        }
    }
}
