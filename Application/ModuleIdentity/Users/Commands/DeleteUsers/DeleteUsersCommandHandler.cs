using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;

namespace Application.ModuleIdentity.Users.Commands.DeleteUsers
{
    public class DeleteUsersCommandHandler : IRequestHandler<DeleteUsersCommand, ApiResult>
    {
        private readonly IUserRepository _repository;

        public DeleteUsersCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(DeleteUsersCommand request, CancellationToken cancellationToken)
        {
            if (request.Ids == null || !request.Ids.Any())
                throw new EmptyFieldException("ID de usuario");

            foreach (var id in request.Ids)
            {
                var user = await _repository.GetByIdAsync(id);
                if (user is null)
                    throw new NotFoundException($"Usuario con ID {id}");
            }

            await _repository.DeleteRangeAsync(request.Ids);

            return new ApiResult(200, $"{request.Ids.Count} usuarios eliminados correctamente.");
        }
    }
}