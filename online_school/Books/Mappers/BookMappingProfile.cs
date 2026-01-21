using AutoMapper;
using online_school.Books.Dto;
using online_school.Books.Models;

namespace online_school.Books.Mappers
{
    public class BookMappingProfile : Profile
    {
        public BookMappingProfile()
        {
            // Create
            CreateMap<BookRequest, Book>();

            // Update
            CreateMap<BookUpdateRequest, Book>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // Response
            CreateMap<Book, BookResponse>();
        }
    }
}
