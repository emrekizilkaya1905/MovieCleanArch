using MovieApi.API.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using MovieApi.Core.Entities;
using MovieApi.Data.Extensions;
using MovieApi.Presentation.Controllers;
using MovieApi.Services.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
    .AddApplicationPart(typeof(CustomBaseController).Assembly);
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    context.ProblemDetails.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddRepositories(builder.Configuration);
builder.Services.AddServices();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
// Supply a standard body for errors without one (including negotiation failures).
app.UseStatusCodePages(async statusContext =>
{
    var context = statusContext.HttpContext;
    var status = context.Response.StatusCode;
    var problem = new ProblemDetails
    {
        Status = status,
        Title = status switch
        {
            406 => "Not Acceptable",
            415 => "Unsupported Media Type",
            404 => "Not Found",
            _ => "Request failed"
        },
        Detail = status switch
        {
            406 => "The requested response format is not supported. Use Accept: application/json.",
            415 => "The request Content-Type is not supported by this endpoint.",
            404 => "The requested resource was not found.",
            _ => "The request could not be completed."
        },
        Instance = context.Request.Path
    };
    problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
    await context.Response.WriteAsJsonAsync(problem, options: null,
        contentType: "application/problem+json", cancellationToken: context.RequestAborted);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.Services.SeedData();
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Movie Clean Architecture API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


