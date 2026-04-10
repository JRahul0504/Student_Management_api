using API_Student_Management.DTOs;
using API_Student_Management.Models;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API_Student_Management.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Student, StudentDto>().ReverseMap();
            CreateMap<CreateStudentDto, Student>();
        }
    }
}
