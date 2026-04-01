namespace Infrastructure.Identity.Interfaces
{
    public interface ITokenGeneratorService
    {
        public string GenerateToken(long id, string names, string[] roles, string identification);
    }
}
