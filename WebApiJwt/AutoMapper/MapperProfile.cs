using AutoMapper;
using WebApiJwt.Models.Dtos;
using WebApiJwt.Models.Entity;

namespace WebApiJwt.AutoMapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<TodoAddDto, Todo>();
        CreateMap<TodoDto, Todo>().ReverseMap();
    }
}