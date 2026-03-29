using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;

namespace Application.ModuleIdentity.Users.Commands.ReactivateUsers
{
    public class ReactivateUsersCommandHandler : IRequestHandler<ReactivateUsersCommand, ApiResult>
    {
        private readonly IUserRepository _repository;

        public ReactivateUsersCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(ReactivateUsersCommand request, CancellationToken cancellationToken)
        {
            if (request.Ids == null || !request.Ids.Any())
                throw new EmptyFieldException("ID de usuario");

            foreach (var id in request.Ids)
            {
                var user = await _repository.GetByIdIncludingInactiveAsync(id);
                if (user is null)
                    throw new NotFoundException("Usuario");
            }

            await _repository.ActivateRangeAsync(request.Ids);

            return new ApiResult(200, $"{request.Ids.Count} usuarios reactivados correctamente.");
        }
    }
}