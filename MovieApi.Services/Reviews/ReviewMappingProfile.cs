using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Core.Entities;
using AutoMapper;

namespace MovieApi.Services.Reviews;

public class ReviewMappingProfile : Profile
{
    public ReviewMappingProfile()
    {
        CreateMap<Review, ReviewDto>();
        CreateMap<ReviewCreateDto, Review>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MovieId, opt => opt.Ignore())
            .ForMember(dest => dest.Movie, opt => opt.Ignore());
    }
}

