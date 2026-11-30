using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using App.Application.Actors;
using App.Application.Movies;
using App.Application.Reviews;

namespace App.Application.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IActorService, ActorService>();
        services.AddScoped<IReviewService, ReviewService>();

        services.AddAutoMapper(config => { }, typeof(ServiceExtension).Assembly);
        services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);
        services.AddFluentValidationAutoValidation();

        return services;
    }
}

