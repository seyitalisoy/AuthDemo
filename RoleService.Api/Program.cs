using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RoleService.Api.Clients;
using RoleService.Api.Common.Exceptions;
using RoleService.Api.Common.Validation.FluentValidation;
using RoleService.Api.Data;
using RoleService.Api.Handlers.Roles.Commands;
using RoleService.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RoleDbContext>(opt =>
{
    opt.UseInMemoryDatabase("RoleDb");
});

builder.Services.Configure<UserServiceClientOptions>(
    builder.Configuration.GetSection("UserService"));

builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>((sp, http) =>
{
    var opt = sp.GetRequiredService<IOptions<UserServiceClientOptions>>().Value;
    http.BaseAddress = new Uri(opt.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(30);
});


builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(AssignRole).Assembly);
});

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddValidatorsFromAssembly(typeof(AssignRole).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(FluentValidationPipeline<,>));

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();