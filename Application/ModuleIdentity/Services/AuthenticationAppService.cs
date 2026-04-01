using Application.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleIdentity.Models;
using Infrastructure.Data.Interfaces.Identity;

namespace Application.ModuleIdentity.Services
{
    public class AuthenticationAppService
    {
        private readonly IAuthenticationRepository _authRepository;
        private readonly IUserRepository _userRepository;

        public AuthenticationAppService(
            IAuthenticationRepository authRepository,
            IUserRepository userRepository)
        {
            _authRepository = authRepository;
            _userRepository = userRepository;
        }

        public async Task<ApiResult<string>> LoginAsync(LoginModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new EmptyFieldException("nombre de usuario");
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new EmptyFieldException("contraseña");

            var token = await _authRepository.AuthenticateAsync(request.Username.Trim(), request.Password);
            return new ApiResult<string>(200, token, "Inicio de sesión exitoso");
        }

        public async Task<ApiResult<string>> ForgotPasswordAsync(ForgotPasswordModel request)
        {
            var email = request.Email?.Trim() ?? "";
            var user = await _userRepository.GetByEmailAsync(email)
                ?? throw new BusinessRuleViolationException("El correo electrónico proporcionado no está registrado.");

            var token = await _authRepository.ForgotPasswordAsync(user.Id);
            return new ApiResult<string>(200, token, "Token de recuperación generado. No se envía correo; guarde este token para restablecer la contraseña.");
        }

        public async Task<ApiResult> ResetPasswordAsync(ResetPasswordModel request)
        {
            await ValidateResetTokenAsync(request.Token!);
            await _authRepository.ResetPasswordAsync(request.Token!, request.NewPassword ?? "");
            return new ApiResult(200, "Contraseña actualizada con éxito.");
        }

        public async Task<ApiResult> ChangePasswordAsync(ChangePasswordModel request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                throw new NotFoundException("El usuario");

            await _authRepository.ChangePasswordAsync(request.UserId, request.CurrentPassword ?? "", request.NewPassword ?? "");
            return new ApiResult(200, "Contraseña actualizada correctamente.");
        }

        private async Task ValidateResetTokenAsync(string token)
        {
            var forgot = await _authRepository.GetByTokenAsync(token);
            if (forgot == null)
                throw new BusinessRuleViolationException("Token invalido.");

            if (forgot.FechaExpiracion < DateTime.Now)
                throw new BusinessRuleViolationException("Lo sentimos, la solicitud ha expirado.");
        }
    }
}
