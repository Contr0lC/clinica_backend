using MediatR;
using Shared.Responses;
using Application.ModuleIdentity.Authentication.Mappers;
using Domain.ModuleIdentity.Authentication.Repositories;
using Application.ModuleIdentity.Authentication.Validators;

namespace Application.ModuleIdentity.Authentication.Commands.ChangePassword
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ApiResult>
    {
        private readonly IAuthenticationRepository _authRepository;
        private readonly AuthenticationMapperApp _mapper;
        private readonly AuthenticationValidator _validator;

        public ChangePasswordCommandHandler(
            IAuthenticationRepository authRepository,
            AuthenticationMapperApp mapper,
            AuthenticationValidator validator)
        {
            _authRepository = authRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<ApiResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateChangePasswordAsync(request);
            var domainModel = _mapper.ToDomainChangePassword(request);
            await _authRepository.ChangePasswordAsync(domainModel);
            return new ApiResult(200, "Contraseña actualizada correctamente.");
        }
    }
}
