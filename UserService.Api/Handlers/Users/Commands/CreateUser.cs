using FluentValidation;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using UserService.Api.Domain;
using UserService.Api.Repositories;

namespace UserService.Api.Handlers.Users.Commands
{

    public class CreateUser
    {
        public class CreateUserHandler : IRequestHandler<CreateUserRequest, CreateUserResponse>
        {
            private readonly IUserRepository _userRepository;
            private readonly IMemoryCache _cache;

            public CreateUserHandler(IUserRepository userRepository, IMemoryCache cache)
            {
                _userRepository = userRepository;
                _cache = cache;
            }

            public async Task<CreateUserResponse> Handle(CreateUserRequest request, CancellationToken cancellationToken)
            {
                var username = request.Username.Trim().ToLower();
                var email = request.Email.Trim().ToLower();
                var fullName = request.FullName.Trim().ToLower();

                if (await _userRepository.UsernameExistsAsync(username, cancellationToken))
                    throw new InvalidOperationException("Username already exists.");

                if (await _userRepository.EmailExistsAsync(email, cancellationToken))
                    throw new InvalidOperationException("Email already exists.");

                var user = new User
                {
                    Username = username,
                    Email = email,
                    FullName = fullName,
                    IsActive = request.IsActive
                };

                var createdUser = await _userRepository.AddAsync(user, cancellationToken);

                _cache.Remove(GetCacheKey(createdUser.Id));

                return new CreateUserResponse
                {
                    Id = createdUser.Id,
                    Username = createdUser.Username,
                    Email = createdUser.Email,
                    FullName = createdUser.FullName,
                    IsActive = createdUser.IsActive
                };
            }

            private static string GetCacheKey(int userId)
            {
                return $"users:{userId}";
            }
        }

        public class CreateUserRequest : IRequest<CreateUserResponse>
        {
            public string Username { get; set; }
            public string Email { get; set; }
            public string FullName { get; set; }
            public bool IsActive { get; set; }
        }

        public class CreateUserResponse
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string FullName { get; set; }
            public bool IsActive { get; set; }
        }

        public class CreateUserValidator : AbstractValidator<CreateUserRequest>
        {
            public CreateUserValidator()
            {
                RuleFor(x => x.Username).NotEmpty().NotNull().MinimumLength(3).MaximumLength(64);

                RuleFor(x => x.Email).NotEmpty().MaximumLength(256).EmailAddress();

                RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(256);
            }
        }

       
    }
}
