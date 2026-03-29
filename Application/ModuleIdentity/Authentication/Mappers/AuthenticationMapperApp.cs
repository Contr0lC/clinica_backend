using Application.ModuleIdentity.Authentication.Commands.ChangePassword;
using Application.ModuleIdentity.Authentication.Commands.Login;
using Application.ModuleIdentity.Authentication.Commands.ResetPassword;
using Domain.ModuleIdentity.Authentication.Events;
using Domain.ModuleIdentity.Authentication.Models;
using Domain.ModuleIdentity.Users.Models;

namespace Application.ModuleIdentity.Authentication.Mappers
{
    public class AuthenticationMapperApp
    {
        public Credentials ToDomainCredentials(LoginCommand command)
        {
            return new Credentials(command.Identification!, command.Password!);
        }

        public ForgotPassword ToDomainForgot(User user)
        {
            return ForgotPassword.Create(user.Id);
        }

        public ForgotPasswordEvent ToEventForgot(User user, string token)
        {
            var email = user.Email.Value;
            var fullName = $"{user.FirstName.Value} {user.LastName.Value}";
            return new ForgotPasswordEvent(email, fullName, token);
        }

        public ResetPassword ToDomainReset(ResetPasswordCommand command)
        {
            return new ResetPassword(command.Token!, command.NewPassword!);
        }

        public ChangePassword ToDomainChangePassword(ChangePasswordCommand command)
        {
            return new ChangePassword
            {
                UserId = command.UserId,
                CurrentPassword = command.CurrentPassword,
                NewPassword = command.NewPassword
            };
        }
    }
}
