namespace Infrastructure.Identity.Interfaces
{
    public interface IUserAccessOperations
    {
        (long Id, string Names, string Identification, IEnumerable<string> Roles) GetCurrentUser();
        
        T SetAudit<T>(T entity, AuditOperation operation);
    }

    public enum AuditOperation
    {
        Add,
        Update,
        Delete
    }
}
