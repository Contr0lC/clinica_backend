using Domain.Shared.Enums;
using Infrastructure.Export;
using Domain.Shared.Exceptions;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Domain.ModuleIdentity.Users.Models;
using Infrastructure.Data.Mappers.Identity;
using Infrastructure.Data.Entities.Identity;
using Domain.ModuleIdentity.Users.Repositories;
using Domain.ModuleIdentity.Authentication.Models;

namespace Infrastructure.Data.Repositories.Identity
{
    public class UserRepository : IUserRepository
    {
        private const string DefaultIdentification = "0950682401";
        
        private readonly ApplicationDbContext _context;
        private readonly UserMapperInfra _mapper;
        private readonly IUserAccessOperations _userAccess;
        private readonly ICryptoService _crypto;
        private readonly AuthenticationMapperInfra _authMapper;
        private readonly IExcelExportService _excelExport;

        public UserRepository(
            ApplicationDbContext context,
            UserMapperInfra mapper,
            IUserAccessOperations userAccess,
            ICryptoService crypto,
            AuthenticationMapperInfra authMapper,
            IExcelExportService excelExport )
        {
            _context = context;
            _mapper = mapper;
            _userAccess = userAccess;
            _crypto = crypto;
            _authMapper = authMapper;
            _excelExport = excelExport;
        }

        public async Task AddAsync(User entity)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var user = _mapper.ToEntity(entity);
                bool isInitialPassword = string.IsNullOrEmpty(user.PasswordHash);

                if (isInitialPassword)
                {
                    var initialPassword = user.Identificacion;
                    user.PasswordHash = _crypto.HashPassword(initialPassword);
                }
                else
                {
                    user.PasswordHash = _crypto.HashPassword(user.PasswordHash);
                }

                if (entity.Roles.Any())
                {
                    var roleIds = entity.Roles.Select(r => r.Id).ToList();
                    var roles = await _context.Roles.Where(r => roleIds.Contains(r.Id)).ToListAsync();
                    user.Roles = roles;
                }

                _userAccess.SetAudit(user, AuditOperation.Add);
                await _context.Users.AddAsync(user);

                if (isInitialPassword)
                {
                    var forgotDomain = ForgotPassword.Create(user.Id);
                    var forgotEntity = _authMapper.ToEntityForgot(forgotDomain);

                    _userAccess.SetAudit(forgotEntity, AuditOperation.Add);
                    await _context.ForgotPasswords.AddAsync(forgotEntity);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(User entity)
        {
            var existing = await _context.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == entity.Id);
            if (existing != null)
            {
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

                _mapper.UpdateEntity(entity, existing);
                _userAccess.SetAudit(existing, AuditOperation.Update);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error saving user: {ex.InnerException?.Message ?? ex.Message}", ex);
                }
            }
        }

        public async Task ActivateAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _userAccess.SetAudit(user, AuditOperation.Update);
                user.Active = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ActivateRangeAsync(List<Guid> ids)
        {
            var idList = ids.ToList();
            if (idList.Count == 0) return;

            var users = await _context.Users.Where(u => idList.Contains(u.Id)).ToListAsync();
            foreach (var user in users)
            {
                _userAccess.SetAudit(user, AuditOperation.Update);
                user.Active = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id && u.Active);

            return user == null ? null : _mapper.ToDomain(user);
        }

        public async Task<User?> GetByIdIncludingInactiveAsync(Guid id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id);

            return user == null ? null : _mapper.ToDomain(user);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email!.ToLower() == email.ToLower() && u.Active);

            return user == null ? null : _mapper.ToDomain(user);
        }

        public async Task<User?> GetByIdentificationAsync(string identification)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Identificacion == identification && u.Active);

            return user == null ? null : _mapper.ToDomain(user);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var users = await _context.Users
                .Include(u => u.Roles)
                .Where(u => 
                    u.Active && 
                    u.Identificacion != null
                    && u.Identificacion != DefaultIdentification
                )
                .AsNoTracking()
                .ToListAsync();

            return users.Select(_mapper.ToDomain);
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _userAccess.SetAudit(user, AuditOperation.Delete);
                user.Active = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRangeAsync(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();
            if (idList.Count == 0) return;

            var users = await _context.Users.Where(u => idList.Contains(u.Id)).ToListAsync();
            foreach (var user in users)
            {
                _userAccess.SetAudit(user, AuditOperation.Delete);
                user.Active = false;
            }

            await _context.SaveChangesAsync();
        }

        public IQueryable<User> Query()
        {
            return _context.Users
                .Include(u => u.Roles)
                .Where(u => 
                    u.Active && 
                    u.Identificacion != null && 
                    u.Identificacion != DefaultIdentification
                )
                .AsNoTracking()
                .Select(u => _mapper.ToDomain(u));
        }

        public IQueryable<User> QueryInactive()
        {
            return _context.Users
                .Include(u => u.Roles)
                .Where(u => 
                    !u.Active &&
                    u.Identificacion != null && 
                    u.Identificacion != DefaultIdentification
                )
                .AsNoTracking()
                .Select(u => _mapper.ToDomain(u));
        }

        public async Task<byte[]> ExportAsync(IEnumerable<Guid> ids, ExportType exportType)
        {
            switch (exportType)
            {
                case ExportType.Excel:
                    return await ExportToExcelAsync(ids);
                case ExportType.Pdf:
                    throw new BusinessRuleViolationException("Exportación a PDF no implementada.");
                default:
                    throw new BusinessRuleViolationException("Ha ocurrido un error inesperado");
            }
        }

        private async Task<byte[]> ExportToExcelAsync(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();

            IEnumerable<UserEntity> users;

            if (idList.Count == 0)
            {
                users = await _context.Users
                    .Where(u => 
                        u.Identificacion != null &&
                        u.Identificacion != DefaultIdentification 
                        //&& u.Active
                    )
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                users = await _context.Users
                    .Where(u => 
                        idList.Contains(u.Id) 
                        // && u.Active
                    )
                    .AsNoTracking()
                    .ToListAsync();
            }

            var domainUsers = users.Select(_mapper.ToDomain).OrderBy(u => u.LastName?.Value ?? "").ToList();

            var headers = new[] { "Identificación", "Nombres", "Apellidos", "Email", "Teléfono"};
            var rows = domainUsers.Select(u => new object?[]
            {
                u.Identification.Value,
                u.FirstName.Value,
                u.LastName?.Value ?? "",
                u.Email.Value,
                u.Phone?.Value ?? ""
            });

            return await _excelExport.ExportAsync("Usuarios", headers, rows);
        }
    }
}
