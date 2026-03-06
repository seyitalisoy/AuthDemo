using FluentValidation;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using UserService.Api.Repositories;

namespace UserService.Api.Handlers.Users.Queries;

public class GetUserById
{
    public class GetUserByIdRequest : IRequest<GetUserByIdResponse>
    {
        public int Id { get; set; }
    }

    public class GetUserByIdResponse
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetUserByIdValidator : AbstractValidator<GetUserByIdRequest>
    {
        public GetUserByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);
        }
    }

    public class GetUserByIdHandler : IRequestHandler<GetUserByIdRequest, GetUserByIdResponse>
    {
        private readonly IUserRepository _repository;
        private readonly IMemoryCache _cache;

        public GetUserByIdHandler(IUserRepository repository, IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<GetUserByIdResponse> Handle(GetUserByIdRequest request, CancellationToken cancellationToken)
        {
            var cacheKey = $"users:{request.Id}";

            if (_cache.TryGetValue(cacheKey, out GetUserByIdResponse cached))
                return cached;

            var user = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (user == null)
                return null;

            var response = new GetUserByIdResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                IsActive = user.IsActive
            };

            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(1));

            return response;
        }
    }
}