using AutoMapper;
using LibraryManagementApi.Domain;
using LibraryManagementApi.Dtos;

namespace LibraryManagementApi.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookListItemDto>();
            CreateMap<Book, BookDetailDto>()
                .ForMember(d => d.Authors, o => o.MapFrom(s => s.Authors.Select(a => $""{a.FirstName} {a.LastName}"")));

            CreateMap<Member, MemberListItemDto>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName));
            CreateMap<Member, MemberDetailDto>();

            CreateMap<Loan, LoanListItemDto>()
                .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book.Title))
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.FullName));
        }
    }
}
