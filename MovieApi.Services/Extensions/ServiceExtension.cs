using MovieApi.Service.Contracts;
using MovieApi.Service.Contracts.Actors;
using MovieApi.Service.Contracts.Movies;
using MovieApi.Service.Contracts.Reviews;
using MovieApi.Services.Actors;
using MovieApi.Services.Movies;
using MovieApi.Services.Reviews;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace MovieApi.Services.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IServiceManager, ServiceManager>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IActorService, ActorService>();
        services.AddScoped<IReviewService, ReviewService>();

        services.AddAutoMapper(config => { }, typeof(ServiceExtension).Assembly);
        services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);
        services.AddFluentValidationAutoValidation();

        return services;
    }
}

