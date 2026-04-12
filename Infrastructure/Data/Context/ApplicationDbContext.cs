using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Enums;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Entities.Catalogo;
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

        #region Catálogo
        public DbSet<CategoriaEntity> Categorias { get; set; }
        public DbSet<ProveedorEntity> Proveedores { get; set; }
        public DbSet<ProductoEntity> Productos { get; set; }
        #endregion

        #region Productos
        public DbSet<ProductoFichaEntity> ProductoFichas { get; set; }
        public DbSet<ProductoFichaLoteEntity> ProductoFichaLotes { get; set; }
        public DbSet<ProductoFichaTrackingEntity> ProductoFichaTrackings { get; set; }
        public DbSet<ProductoFichaSolicitudAbastecimientoEntity> ProductoFichaSolicitudAbastecimientos { get; set; }
        #endregion

        #region Inventario
        public DbSet<InventarioEntity> Inventarios { get; set; }
        public DbSet<InventarioDetalleEntity> InventarioDetalles { get; set; }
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

            modelBuilder.Entity<CategoriaEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoEntity>()
                .HasOne(p => p.Categoria)
                .WithMany(t => t.Productos)
                .HasForeignKey(p => p.CategoriaId)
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

            modelBuilder.Entity<ProductoFichaLoteEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoFichaLoteEntity>()
                .HasOne(l => l.ProductoFicha)
                .WithMany(f => f.Lotes)
                .HasForeignKey(l => l.ProductoFichaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductoFichaTrackingEntity>()
                .Property(e => e.Operacion)
                .HasConversion<string>();

            modelBuilder.Entity<ProductoFichaTrackingEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoFichaTrackingEntity>()
                .HasOne(t => t.ProductoFicha)
                .WithMany(f => f.Trackings)
                .HasForeignKey(t => t.ProductoFichaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductoFichaTrackingEntity>()
                .HasOne(t => t.ProductoFichaLote)
                .WithMany(l => l.Trackings)
                .HasForeignKey(t => t.ProductoFichaLoteId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ProductoFichaSolicitudAbastecimientoEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<ProductoFichaSolicitudAbastecimientoEntity>()
                .HasOne(s => s.ProductoFicha)
                .WithMany()
                .HasForeignKey(s => s.ProductoFichaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventario
            modelBuilder.Entity<InventarioEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<InventarioEntity>()
                .Property(e => e.Tipo)
                .HasConversion<string>();

            modelBuilder.Entity<InventarioEntity>()
                .Property(e => e.Estado)
                .HasConversion<string>();

            modelBuilder.Entity<InventarioEntity>()
                .HasOne(i => i.Categoria)
                .WithMany()
                .HasForeignKey(i => i.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<InventarioEntity>()
                .HasOne(i => i.InventarioOrigen)
                .WithMany()
                .HasForeignKey(i => i.InventarioOrigenId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<InventarioDetalleEntity>()
                .Property(e => e.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<InventarioDetalleEntity>()
                .HasOne(d => d.Inventario)
                .WithMany(i => i.Detalles)
                .HasForeignKey(d => d.InventarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InventarioDetalleEntity>()
                .HasOne(d => d.ProductoFicha)
                .WithMany()
                .HasForeignKey(d => d.ProductoFichaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
