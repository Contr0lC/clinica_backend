using Application.ModuleIdentity.Authentication.Commands.ChangePassword;
using Application.ModuleIdentity.Authentication.Commands.Login;
using Application.ModuleIdentity.Authentication.Commands.ResetPassword;
using Domain.ModuleIdentity.Authentication.Repositories;
using Domain.ModuleIdentity.Users.Repositories;
using Domain.Shared.Exceptions;

namespace Application.ModuleIdentity.Authentication.Validators
{
    public class AuthenticationValidator
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthenticationRepository _authRepository;

        public AuthenticationValidator(
            IUserRepository userRepository,
            IAuthenticationRepository authRepository )
        {
            _userRepository = userRepository;
            _authRepository = authRepository;
        }

        public async Task ValidateChangePasswordAsync(ChangePasswordCommand command)
        {
            var user = await _userRepository.GetByIdAsync(command.UserId);
            if (user == null)
                throw new NotFoundException("El usuario");
        }

        public async Task ValidateResetPasswordAsync(ResetPasswordCommand command)
        {
            var forgetExists = await _authRepository.GetByTokenAsync(command.Token!);
            if (forgetExists == null)
            {
                throw new BusinessRuleViolationException("Token invalido.");
            }

            if (forgetExists.ExpirationDate < DateTime.Now)
            {
                throw new BusinessRuleViolationException("Lo sentimos, la solicitud ha expirado.");
            }
        }
    }
}
