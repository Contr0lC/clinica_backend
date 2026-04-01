namespace Infrastructure.Data.Interfaces.Identity
{
    public record ForgotPasswordTokenInfo(long UsuarioId, DateTime FechaExpiracion);

    public interface IAuthenticationRepository
    {
        Task<string> AuthenticateAsync(string username, string password);
        Task<string> ForgotPasswordAsync(long userId);
        Task ResetPasswordAsync(string token, string newPassword);
        Task<ForgotPasswordTokenInfo?> GetByTokenAsync(string token);
        Task ChangePasswordAsync(long userId, string currentPassword, string newPassword);
    }
}
