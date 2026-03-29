namespace Domain.ModuleIdentity.Authentication.Models
{
    public class ForgotPassword
    {
        public Guid UserId { get; private set; }
        public string Token { get; private set; }
        public DateTime ExpirationDate { get; private set; }

        public ForgotPassword(Guid userId, string token, DateTime expirationDate)
        {
            UserId = userId;
            Token = token;
            ExpirationDate = expirationDate;
        }

        public static ForgotPassword Create(Guid userId)
        {
            return Create(userId, Guid.NewGuid().ToString(), DateTime.Now.AddDays(7));
        }

        public static ForgotPassword Create(Guid userId, string token, DateTime expirationDate)
        {
            return new ForgotPassword(userId, token, expirationDate);
        }
    }
}
