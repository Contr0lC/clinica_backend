using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommand : IRequest<ApiResult>
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }
}