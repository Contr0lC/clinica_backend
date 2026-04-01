using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Exceptions;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Infrastructure.Data.Repositories.Identity
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenGeneratorService _token;
        private readonly ICryptoService _crypto;
        private readonly IUserAccessOperations _userAccess;

        public AuthenticationRepository(
            ApplicationDbContext context,
            ITokenGeneratorService token,
            ICryptoService crypto,
            IUserAccessOperations userAccess)
        {
            _context = context;
            _token = token;
            _crypto = crypto;
            _userAccess = userAccess;
        }

        public async Task<string> AuthenticateAsync(string username, string password)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.NombreUsuario!.ToLower() == username.ToLower());

            if (user == null)
                throw new AuthenticationFailedException("El nombre de usuario no está registrado.");

            if (!user.Activo)
                throw new AuthenticationFailedException("Usuario inactivo. Contacte al administrador.");

            var forgot = await _context.ForgotPasswords
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.UsuarioId == user.Id && t.Activo);

            if (forgot != null)
            {
                if (!_crypto.VerifyPassword(password, user.HashContrasena!))
                    throw new AuthenticationFailedException("Credenciales incorrectas.");

                throw new TemporaryPasswordException("Debe actualizar la contraseña antes de continuar.", forgot.Token!);
            }

            if (!_crypto.VerifyPassword(password, user.HashContrasena!))
                throw new AuthenticationFailedException("Credenciales incorrectas.");

            var fullName = $"{user.Nombres} {user.Apellidos}";
            var roles = user.Roles.Select(r => r.Nombre!).ToArray();
            return _token.GenerateToken(user.Id, fullName, roles, user.NombreUsuario!);
        }

        public async Task<string> ForgotPasswordAsync(long userId)
        {
            var activeRequests = await _context.ForgotPasswords
                .Where(r => r.UsuarioId == userId && r.Activo)
                .ToListAsync();

            foreach (var request in activeRequests)
            {
                request.Activo = false;
                _userAccess.SetAudit(request, AuditOperation.Update);
            }

            var token = Guid.NewGuid().ToString();
            var forgotEntity = new ForgotPasswordEntity
            {
                UsuarioId = userId,
                Token = token,
                FechaExpiracion = DateTime.Now.AddDays(7),
                Activo = true
            };

            _userAccess.SetAudit(forgotEntity, AuditOperation.Add);

            await _context.ForgotPasswords.AddAsync(forgotEntity);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task ResetPasswordAsync(string token, string newPassword)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var forgotEntity = await _context.ForgotPasswords
                    .FirstOrDefaultAsync(r => r.Token == token && r.Activo && r.FechaExpiracion > DateTime.Now);

                if (forgotEntity == null)
                    throw new NotFoundException("Token inválido o expirado");

                var userEntity = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == forgotEntity.UsuarioId && u.Activo);

                if (userEntity == null)
                    throw new NotFoundException("Usuario");

                userEntity.HashContrasena = _crypto.HashPassword(newPassword);
                _userAccess.SetAudit(userEntity, AuditOperation.Update);

                forgotEntity.Activo = false;
                _userAccess.SetAudit(forgotEntity, AuditOperation.Update);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ForgotPasswordTokenInfo?> GetByTokenAsync(string token)
        {
            var entity = await _context.ForgotPasswords
                .AsNoTracking()
                .FirstOrDefaultAsync(fp => fp.Token == token && fp.Activo);

            return entity == null ? null : new ForgotPasswordTokenInfo(entity.UsuarioId, entity.FechaExpiracion);
        }

        public async Task ChangePasswordAsync(long userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.Activo);

            if (user == null)
                throw new NotFoundException("Usuario");

            if (!_crypto.VerifyPassword(currentPassword, user.HashContrasena!))
                throw new AuthenticationFailedException("La contraseña actual no es correcta.");

            if (_crypto.VerifyPassword(newPassword, user.HashContrasena!))
                throw new BusinessRuleViolationException("La nueva contraseña no puede ser igual a la actual.");

            user.HashContrasena = _crypto.HashPassword(newPassword);
            _userAccess.SetAudit(user, AuditOperation.Update);
            await _context.SaveChangesAsync();
        }
    }
}
