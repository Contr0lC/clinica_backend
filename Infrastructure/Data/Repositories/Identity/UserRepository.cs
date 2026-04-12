using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Infrastructure.Data.Repositories.Identity
{
    public class UserRepository : IUserRepository
    {
        private const string DefaultIdentification = "0900000000";

        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;
        private readonly ICryptoService _crypto;

        public UserRepository(
            ApplicationDbContext context,
            IUserAccessOperations userAccess,
            ICryptoService crypto)
        {
            _context = context;
            _userAccess = userAccess;
            _crypto = crypto;
        }

        public async Task<UserEntity> AddAsync(UserEntity entity)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                entity.HashContrasena = _crypto.HashPassword(entity.HashContrasena!);

                if (entity.Roles.Any())
                {
                    var roleIds = entity.Roles.Select(r => r.Id).ToList();
                    var roles = await _context.Roles.Where(r => roleIds.Contains(r.Id)).ToListAsync();
                    entity.Roles = roles;
                }

                _userAccess.SetAudit(entity, AuditOperation.Add);
                await _context.Users.AddAsync(entity);
                await _context.SaveChangesAsync();

                var forgotPassword = new ForgotPasswordEntity
                {
                    UsuarioId = entity.Id,
                    Token = Guid.NewGuid().ToString(),
                    FechaExpiracion = DateTime.UtcNow.AddDays(30),
                    Activo = true,
                };
                _userAccess.SetAudit(forgotPassword, AuditOperation.Add);
                await _context.ForgotPasswords.AddAsync(forgotPassword);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return entity;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<UserEntity?> UpdateAsync(UserEntity entity)
        {
            var existing = await _context.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == entity.Id);
            if (existing == null)
                return null;

            var newRoleIds = entity.Roles.Select(r => r.Id).ToList();
            var currentRoleIds = existing.Roles.Select(r => r.Id).ToList();

            if (!newRoleIds.SequenceEqual(currentRoleIds))
            {
                existing.Roles.Clear();
                var roles = await _context.Roles.Where(r => newRoleIds.Contains(r.Id)).ToListAsync();
                foreach (var role in roles)
                {
                    existing.Roles.Add(role);
                }
            }

            existing.NombreUsuario = entity.NombreUsuario;
            existing.Nombres = entity.Nombres;
            existing.Apellidos = entity.Apellidos;
            existing.CorreoElectronico = entity.CorreoElectronico;
            existing.Identificacion = entity.Identificacion;
            existing.Telefono = entity.Telefono;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving user: {ex.InnerException?.Message ?? ex.Message}", ex);
            }

            return existing;
        }

        public async Task<UserEntity?> GetByIdAsync(long id)
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id && u.Activo);
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.CorreoElectronico!.ToLower() == email.ToLower() && u.Activo);
        }

        public async Task<UserEntity?> GetByNombreUsuarioAsync(string nombreUsuario)
        {
            var normalized = nombreUsuario.Trim().ToLowerInvariant();
            return await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.NombreUsuario!.ToLower() == normalized && u.Activo);
        }

        public async Task<UserEntity?> GetByIdentificationAsync(string identification)
        {
            return await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Identificacion == identification && u.Activo);
        }

        public async Task<IEnumerable<UserEntity>> GetAllAsync()
        {
            return await ListableUsersQuery(search: null)
                .OrderBy(u => u.Apellidos)
                .ToListAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _userAccess.SetAudit(user, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<UserEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var ordered = ListableUsersQuery(search).OrderBy(u => u.Apellidos);

            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<UserEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        private IQueryable<UserEntity> ListableUsersQuery(string? search)
        {
            var query = _context.Users
                .Include(u => u.Roles)
                .Where(u =>
                    u.Activo &&
                    u.Identificacion != null &&
                    u.Identificacion != DefaultIdentification)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    (u.NombreUsuario != null && EF.Functions.Like(u.NombreUsuario, $"%{term}%")) ||
                    (u.Identificacion != null && EF.Functions.Like(u.Identificacion, $"%{term}%")) ||
                    (u.Nombres != null && EF.Functions.Like(u.Nombres, $"%{term}%")) ||
                    (u.Apellidos != null && EF.Functions.Like(u.Apellidos, $"%{term}%")));
            }

            return query;
        }
    }
}

