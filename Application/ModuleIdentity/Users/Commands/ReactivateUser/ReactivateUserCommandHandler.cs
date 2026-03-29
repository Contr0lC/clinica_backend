using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;

namespace Application.ModuleIdentity.Users.Commands.ReactivateUser
{
    public class ReactivateUserCommandHandler : IRequestHandler<ReactivateUserCommand, ApiResult>
    {
        private readonly IUserRepository _repository;

        public ReactivateUserCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(ReactivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdIncludingInactiveAsync(request.Id);

            if (user is null)
                throw new NotFoundException("Usuario");

            await _repository.ActivateAsync(request.Id);

            return new ApiResult(200, "Usuario reactivado correctamente.");
        }
    }
}