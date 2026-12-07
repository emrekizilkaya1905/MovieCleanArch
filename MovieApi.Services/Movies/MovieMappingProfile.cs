using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.Entities;
using AutoMapper;

namespace MovieApi.Services.Movies;

public class MovieMappingProfile : Profile
{
    public MovieMappingProfile()
    {
        CreateMap<Genre, MovieApi.Core.DTOs.Movies.V2.GenreV2Dto>();
        CreateMap<Movie, MovieApi.Core.DTOs.Movies.V2.MovieV2Dto>();
        CreateMap<Movie, MovieDto>().ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Genre.Name));
        CreateMap<MovieCreateDto, Movie>()
            .ForMember(dest => dest.Genre, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MovieActors, opt => opt.Ignore())
            .ForMember(dest => dest.Details, opt => opt.Ignore())
            .ForMember(dest => dest.Actors, opt => opt.Ignore())
            .ForMember(dest => dest.Reviews, opt => opt.Ignore());
        CreateMap<MovieUpdateDto, Movie>()
            .ForMember(dest => dest.Genre, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MovieActors, opt => opt.Ignore())
            .ForMember(dest => dest.Details, opt => opt.Ignore())
            .ForMember(dest => dest.Actors, opt => opt.Ignore())
            .ForMember(dest => dest.Reviews, opt => opt.Ignore());
    }
}


