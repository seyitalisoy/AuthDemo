using FluentValidation;
using MediatR;
using RoleService.Api.Clients;
using RoleService.Api.Repositories;

namespace RoleService.Api.Handlers.Roles.Queries;

public class CheckRole
{
    public class CheckRoleHandler : IRequestHandler<CheckRoleRequest, CheckRoleResponse>
    {
        private readonly IRoleRepository _repository;
        private readonly IUserServiceClient _userClient;

        public CheckRoleHandler(IRoleRepository repository, IUserServiceClient userClient)
        {
            _repository = repository;
            _userClient = userClient;
        }

        public async Task<CheckRoleResponse> Handle(CheckRoleRequest request, CancellationToken cancellationToken)
        {
            var role = request.Role.Trim().ToLower();

            // UserService çağrısı
            var user = await _userClient.GetUserByIdAsync(request.UserId, cancellationToken);

            if (user == null)
                throw new InvalidOperationException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException("User is not active.");

            var exists = await _repository.RoleExistsAsync(request.UserId, role, cancellationToken);

            return new CheckRoleResponse
            {
                HasRole = exists
            };
        }
    }


    public class CheckRoleRequest : IRequest<CheckRoleResponse>
    {
        public int UserId { get; set; }
        public string Role { get; set; }
    }

    public class CheckRoleResponse
    {
        public bool HasRole { get; set; }
    }

    public class CheckRoleValidator : AbstractValidator<CheckRoleRequest>
    {
        public CheckRoleValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);

            RuleFor(x => x.Role).NotNull().NotEmpty().MaximumLength(64);
        }
    }

    
}