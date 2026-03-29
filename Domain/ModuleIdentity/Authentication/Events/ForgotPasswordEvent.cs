namespace Domain.ModuleIdentity.Authentication.Events
{
    public class ForgotPasswordEvent
    {
        public string Email { get; }
        public string FullName { get; set; }
        public string Token { get; }

        public ForgotPasswordEvent(string email, string fullName, string token)
        {
            Email = email;
            FullName = fullName;
            Token = token;
        }
    }
}
