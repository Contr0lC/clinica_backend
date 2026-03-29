namespace Infrastructure.Identity.Interfaces
{
    public interface ITokenGeneratorService
    {
        public string GenerateToken(Guid id, string names, string[] roles, string identification);
    }
}
