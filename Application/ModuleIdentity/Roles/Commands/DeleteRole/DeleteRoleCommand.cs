using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Commands.DeleteRole
{
    public class DeleteRoleCommand : IRequest<ApiResult>
    {
        public Guid Id { get; set; }
    }
}