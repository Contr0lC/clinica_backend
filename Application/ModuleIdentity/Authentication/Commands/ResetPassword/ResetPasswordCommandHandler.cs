using MediatR;
using Shared.Responses;
using Application.ModuleIdentity.Authentication.Mappers;
using Domain.ModuleIdentity.Authentication.Repositories;
using Application.ModuleIdentity.Authentication.Validators;

namespace Application.ModuleIdentity.Authentication.Commands.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ApiResult>
    {
        private readonly IAuthenticationRepository _accountRepository;
        private readonly AuthenticationMapperApp _mapper;
        private readonly AuthenticationValidator _validator;

        public ResetPasswordCommandHandler(
            IAuthenticationRepository accountRepository,
            AuthenticationMapperApp mapper,
            AuthenticationValidator validator )
        {
            _accountRepository = accountRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<ApiResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateResetPasswordAsync(request);
            var reset = _mapper.ToDomainReset(request);
            await _accountRepository.ResetPasswordAsync(reset);
            return new ApiResult(200, "Contraseña actualizada con éxito.");
        }
    }
}
