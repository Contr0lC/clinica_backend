namespace Application.ModuleIdentity.Models
{
    public class LoginModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class ForgotPasswordModel
    {
        public string? Email { get; set; }
    }

    public class ResetPasswordModel
    {
        public string? Token { get; set; }
        public string? NewPassword { get; set; }
    }

    public class ChangePasswordModel
    {
        public long UserId { get; set; }
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}
