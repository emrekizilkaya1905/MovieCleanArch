using AutoMapper;
using App.Domain.Entities;
using App.Application.Actors.Create;
using App.Application.Actors.Update;

namespace App.Application.Actors;

public class ActorMappingProfile : Profile
{
    public ActorMappingProfile()
    {
        CreateMap<Actor, ActorDto>();
        CreateMap<ActorCreateDto, Actor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MovieActors, opt => opt.Ignore())
            .ForMember(dest => dest.Movies, opt => opt.Ignore());
        CreateMap<ActorUpdateDto, Actor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MovieActors, opt => opt.Ignore())
            .ForMember(dest => dest.Movies, opt => opt.Ignore());
    }
}


