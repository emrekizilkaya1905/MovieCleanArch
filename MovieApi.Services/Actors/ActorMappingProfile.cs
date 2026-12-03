using AutoMapper;
using MovieApi.Core.Entities;
using MovieApi.Services.Actors.Create;
using MovieApi.Services.Actors.Update;

namespace MovieApi.Services.Actors;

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


