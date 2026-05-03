using AutoMapper;
using Taskz.api.Dtos;
using Taskz.api.Models;

namespace Taskz.api.Services.MapperProfle
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, RegisterDto>(); // <source, destination>
            CreateMap<TaskRequestDto, TaskWork>(); // <source, destination>
        }
    }
}
