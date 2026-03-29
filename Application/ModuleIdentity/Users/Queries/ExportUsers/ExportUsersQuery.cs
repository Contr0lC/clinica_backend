using MediatR;

namespace Application.ModuleIdentity.Users.Queries.ExportUsers
{
    public class ExportUsersQuery : IRequest<byte[]>
    {
        public List<Guid> Ids { get; set; } = [];
    }
}