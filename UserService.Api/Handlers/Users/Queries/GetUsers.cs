using FluentValidation;
using MediatR;
using UserService.Api.Repositories;

namespace UserService.Api.Handlers.Users.Queries;

public class GetUsers
{
    public class GetUsersRequest : IRequest<List<GetUsersResponse>>
    {
    }

    public class GetUsersResponse
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetUsersValidator : AbstractValidator<GetUsersRequest>
    {
        public GetUsersValidator()
        {
            
        }
    }

    public class GetUsersHandler : IRequestHandler<GetUsersRequest, List<GetUsersResponse>>
    {
        private readonly IUserRepository _repository;

        public GetUsersHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetUsersResponse>> Handle(GetUsersRequest request, CancellationToken cancellationToken)
        {
            var users = await _repository.ListAsync(cancellationToken);

            return users.Select(u => new GetUsersResponse
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                IsActive = u.IsActive
            }).ToList();
        }
    }
}