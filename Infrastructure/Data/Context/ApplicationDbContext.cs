using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        #region Identity
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<PermissionEntity> Permissions { get; set; }
        public DbSet<ForgotPasswordEntity> ForgotPasswords { get; set; }
        public DbSet<ModulePermissionsEntity> ModulePermissions { get; set; }
        public DbSet<RolePermissionEntity> RolePermissions { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolePermissionEntity>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });
        }
    }
}
