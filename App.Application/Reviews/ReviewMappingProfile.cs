using AutoMapper;
using App.Domain.Entities;
using App.Application.Reviews.Create;

namespace App.Application.Reviews;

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

