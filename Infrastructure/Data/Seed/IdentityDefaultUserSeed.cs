using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Infrastructure.Data.Seed
{
    public static class IdentityDefaultUserSeed
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            IUserAccessOperations userAccess,
            IUserRepository userRepository,
            ICryptoService crypto)
        {
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Nombre == "ADMIN");
            if (adminRole == null) return;

            var existingUser = await userRepository.GetByEmailAsync("test@plantilla.com");
            var existingIdentification = await userRepository.GetByIdentificationAsync("0950682401");
            var existingNombreUsuario = await userRepository.GetByNombreUsuarioAsync("test@clinica.com");

            if (existingUser != null || existingIdentification != null || existingNombreUsuario != null) return;

            var user = new UserEntity
            {
                NombreUsuario = "test@clinica.com",
                Identificacion = "0900000000",
                Nombres = "Test",
                Apellidos = null,
                CorreoElectronico = "test@clinica.com",
                Telefono = null,
                HashContrasena = crypto.HashPassword("Root@12345"),
                Roles = new List<RoleEntity> { adminRole }
            };

            userAccess.SetAudit(user, AuditOperation.Add);
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }
    }
}
