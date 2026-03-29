using Domain.ModuleIdentity.Authentication.Models;

namespace Domain.ModuleIdentity.Authentication.Repositories
{
    public interface IAuthenticationRepository
    {
        Task<string> AuthenticateAsync(Credentials entity);
        Task ForgotPasswordAsync(ForgotPassword forgot);
        Task ResetPasswordAsync(ResetPassword resetPassword);
        Task<ForgotPassword?> GetByTokenAsync(string token);
        Task ChangePasswordAsync(ChangePassword changePassword);
    }
}
