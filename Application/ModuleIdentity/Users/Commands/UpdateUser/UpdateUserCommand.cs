using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<ApiResult>
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public List<Guid>? RoleIds { get; set; }
    }
}
