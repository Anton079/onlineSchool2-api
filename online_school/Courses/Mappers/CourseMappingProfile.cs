using AutoMapper;
using online_school.Courses.Dto;
using online_school.Courses.Models;

namespace online_school.Courses.Mappers
{
    public class CourseMappingProfile : Profile
    {
        public CourseMappingProfile()
        {
            // Create
            CreateMap<CourseRequest, Course>();

            // Update
            CreateMap<CourseUpdateRequest, Course>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // Response
            CreateMap<Course, CourseResponse>();
        }
    }
}
