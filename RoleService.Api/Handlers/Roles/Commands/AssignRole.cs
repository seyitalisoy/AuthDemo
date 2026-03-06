using FluentValidation;
using MediatR;
using RoleService.Api.Clients;
using RoleService.Api.Domain;
using RoleService.Api.Repositories;

namespace RoleService.Api.Handlers.Roles.Commands;

public class AssignRole
{
    public class AssignRoleHandler : IRequestHandler<AssignRoleRequest, AssignRoleResponse>
    {
        private readonly IRoleRepository _repository;
        private readonly IUserServiceClient _userClient;

        public AssignRoleHandler(IRoleRepository repository, IUserServiceClient userClient)
        {
            _repository = repository;
            _userClient = userClient;
        }

        public async Task<AssignRoleResponse> Handle(AssignRoleRequest request, CancellationToken cancellationToken)
        {
            var role = request.Role.Trim().ToLower();

            // UserService çağrısı
            var user = await _userClient.GetUserByIdAsync(request.UserId, cancellationToken);

            if (user == null)
                throw new InvalidOperationException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException("User is not active.");

            // duplicate role kontrolü
            var exists = await _repository.RoleExistsAsync(request.UserId, role, cancellationToken);

            if (exists)
                throw new InvalidOperationException("Role already assigned.");

            var entity = new UserRole
            {
                UserId = request.UserId,
                RoleName = role
            };

            var created = await _repository.AddAsync(entity, cancellationToken);

            return new AssignRoleResponse
            {
                Id = created.Id,
                UserId = created.UserId,
                Role = created.RoleName
            };
        }
    }


    public class AssignRoleRequest : IRequest<AssignRoleResponse>
    {
        public int UserId { get; set; }
        public string Role { get; set; }
    }

    public class AssignRoleResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; }
    }


    public class AssignRoleValidator : AbstractValidator<AssignRoleRequest>
    {
        public AssignRoleValidator()
        {
            //application level rules
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Role).NotNull().NotEmpty().MaximumLength(64);
        }
    }
}