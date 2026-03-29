using MediatR;
using Domain.Shared.Enums;
using Domain.ModuleIdentity.Users.Repositories;

namespace Application.ModuleIdentity.Users.Queries.ExportUsers
{
    public class ExportUsersQueryHandler : IRequestHandler<ExportUsersQuery, byte[]>
    {
        private readonly IUserRepository _repository;

        public ExportUsersQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<byte[]> Handle(ExportUsersQuery request, CancellationToken cancellationToken)
        {
            return await _repository.ExportAsync(request.Ids, ExportType.Excel);
        }
    }
}