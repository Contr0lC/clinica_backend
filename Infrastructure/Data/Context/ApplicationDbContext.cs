using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Entities.Proveedor;
using Infrastructure.Data.Entities.Productos;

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

        #region Proveedor
        public DbSet<ProveedorEntity> Proveedores { get; set; }
        #endregion

        #region Catálogo
        public DbSet<TipoEntity> Tipos { get; set; }
        #endregion

        #region Productos
        public DbSet<ProductoEntity> Productos { get; set; }
        public DbSet<ProductoFichaEntity> ProductoFichas { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<RoleEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<PermissionEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ModulePermissionsEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ForgotPasswordEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<RolePermissionEntity>()
                .HasKey(rp => new { rp.RolId, rp.PermisoId });

            modelBuilder.Entity<RolePermissionEntity>()
                .HasOne(rp => rp.Rol)
                .WithMany(r => r.PermisosRol)
                .HasForeignKey(rp => rp.RolId);

            modelBuilder.Entity<RolePermissionEntity>()
                .HasOne(rp => rp.Permiso)
                .WithMany()
                .HasForeignKey(rp => rp.PermisoId);

            modelBuilder.Entity<PermissionEntity>()
                .HasOne(p => p.ModuloPermisos)
                .WithMany(m => m.Permisos)
                .HasForeignKey(p => p.ModuloPermisosId);

            modelBuilder.Entity<ProveedorEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<TipoEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoEntity>()
                .HasOne(p => p.Tipo)
                .WithMany(t => t.Productos)
                .HasForeignKey(p => p.TipoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductoFichaEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoFichaEntity>()
                .HasOne(f => f.Producto)
                .WithMany(p => p.Fichas)
                .HasForeignKey(f => f.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductoFichaEntity>()
                .HasOne(f => f.Proveedor)
                .WithMany()
                .HasForeignKey(f => f.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
