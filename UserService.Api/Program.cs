using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Common.Exceptions;
using UserService.Api.Common.Validation.FluentValidation;
using UserService.Api.Data;
using UserService.Api.Handlers.Users.Commands;
using UserService.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddDbContext<UserDbContext>(opt =>
{
    opt.UseInMemoryDatabase("UserDb");
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateUser).Assembly);
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddValidatorsFromAssembly(typeof(CreateUser).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(FluentValidationPipeline<,>));

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();