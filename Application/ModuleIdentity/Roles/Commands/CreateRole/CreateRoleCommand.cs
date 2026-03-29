using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Commands.CreateRole
{
    public class CreateRoleCommand : IRequest<ApiResult>
    {
        public string? Name { get; set; }
    }
}
