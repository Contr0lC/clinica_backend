using Domain.Shared.Exceptions;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Mappers.Identity;
using Domain.ModuleIdentity.Authentication.Models;
using Domain.ModuleIdentity.Authentication.Repositories;

namespace Infrastructure.Data.Repositories.Identity
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenGeneratorService _token;
        private readonly ICryptoService _crypto;
        private readonly AuthenticationMapperInfra _mapper;
        private readonly IUserAccessOperations _userAccess;

        public AuthenticationRepository(
            ApplicationDbContext context,
            ITokenGeneratorService token,
            ICryptoService crypto,
            AuthenticationMapperInfra mapper,
            IUserAccessOperations userAccess)
        {
            _context = context;
            _token = token;
            _crypto = crypto;
            _mapper = mapper;
            _userAccess = userAccess;
        }

        public async Task<string> AuthenticateAsync(Credentials entity)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Identificacion!.ToLower() == entity.Identification.ToLower());

            if (user == null)
                throw new AuthenticationFailedException("El número de identificación no está registrado.");

            if (!user.Active)
                throw new AuthenticationFailedException("Usuario inactivo. Contacte al administrador.");

            var forgot = await _context.ForgotPasswords
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserId == user.Id && t.Active);

            if (forgot != null)
            {
                if (!_crypto.VerifyPassword(entity.Password, user.PasswordHash!))
                    throw new AuthenticationFailedException("Credenciales incorrectas.");

                throw new TemporaryPasswordException("Debe actualizar la contraseña antes de continuar.", forgot.Token!);
            }

            if (!_crypto.VerifyPassword(entity.Password, user.PasswordHash!))
                throw new AuthenticationFailedException("Credenciales incorrectas.");

            var fullName = $"{user.FirstName} {user.LastName}";
            var roles = user.Roles.Select(r => r.Name!).ToArray();
            return _token.GenerateToken(user.Id, fullName, roles, user.Identificacion!);
        }

        public async Task ForgotPasswordAsync(ForgotPassword entity)
        {
            var activeRequests = await _context.ForgotPasswords
                .Where(r => r.UserId == entity.UserId && r.Active)
                .ToListAsync();

            foreach (var request in activeRequests)
            {
                request.Active = false;
                _userAccess.SetAudit(request, AuditOperation.Update);
            }

            var forgotEntity = _mapper.ToEntityForgot(entity);
            _userAccess.SetAudit(forgotEntity, AuditOperation.Add);

            await _context.ForgotPasswords.AddAsync(forgotEntity);
            await _context.SaveChangesAsync();
        }

        public async Task ResetPasswordAsync(ResetPassword resetPassword)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var forgotEntity = await _context.ForgotPasswords
                    .FirstOrDefaultAsync(r => r.Token == resetPassword.Token && r.Active && r.ExpirationDate > DateTime.Now);

                if (forgotEntity == null)
                    throw new NotFoundException("Token inválido o expirado.");

                var userEntity = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == forgotEntity.UserId && u.Active);

                if (userEntity == null)
                    throw new NotFoundException("Usuario no encontrado.");

                userEntity.PasswordHash = _crypto.HashPassword(resetPassword.NewPassword.Value);
                _userAccess.SetAudit(userEntity, AuditOperation.Update);

                forgotEntity.Active = false;
                _userAccess.SetAudit(forgotEntity, AuditOperation.Update);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw new TransactionFailedException("No se pudo completar la actualización de la contraseña.");
            }
        }

        public async Task<ForgotPassword?> GetByTokenAsync(string token)
        {
            var entity = await _context.ForgotPasswords
                .AsNoTracking()
                .FirstOrDefaultAsync(fp => fp.Token == token && fp.Active);

            return entity == null ? null : _mapper.ToDomainForgot(entity);
        }

        public async Task ChangePasswordAsync(ChangePassword changePassword)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == changePassword.UserId && u.Active);

            if (user == null)
                throw new NotFoundException("Usuario no encontrado.");

            if (!_crypto.VerifyPassword(changePassword.CurrentPassword, user.PasswordHash!))
                throw new AuthenticationFailedException("La contraseña actual no es correcta.");

            if (_crypto.VerifyPassword(changePassword.NewPassword, user.PasswordHash!))
                throw new BusinessRuleViolationException("La nueva contraseña no puede ser igual a la actual.");

            user.PasswordHash = _crypto.HashPassword(changePassword.NewPassword);
            _userAccess.SetAudit(user, AuditOperation.Update);
            await _context.SaveChangesAsync();
        }
    }
}
