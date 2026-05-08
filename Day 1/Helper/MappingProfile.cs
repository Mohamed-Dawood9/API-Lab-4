using AutoMapper;
using Day_1.DTOs;
using Day_1.Model;

namespace Day_1.Helper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Student,StudentDTO>().ReverseMap();
            CreateMap<Department,DepartmentDto>().ReverseMap();
            CreateMap<Department,DepartmentWithStdNamesAndCountDTO>()
                        .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.Students.Count))
                        .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Students.Count>1?"overload":"normal"))
                        .ReverseMap();
        }
    }
}
