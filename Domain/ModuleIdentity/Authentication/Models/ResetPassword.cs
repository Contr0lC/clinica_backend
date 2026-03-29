using Domain.Shared.ValueObjects;

namespace Domain.ModuleIdentity.Authentication.Models
{
    public class ResetPassword
    {
        public string Token { get; private set; }
        public Password NewPassword { get; private set; }

        public ResetPassword(string token, string newPassword)
        {
            Token = token;
            NewPassword = Password.Create(newPassword);
        }
    }
}
