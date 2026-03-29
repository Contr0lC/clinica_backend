using Domain.Shared.Enums;
using Infrastructure.Export;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Domain.ModuleIdentity.Roles.Enums;
using Domain.ModuleIdentity.Roles.Models;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Mappers.Identity;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Infrastructure.Data.Repositories.Identity
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;
        private readonly RoleMapperInfra _mapper;
        private readonly IExcelExportService _excelExport;

        public RoleRepository(
            ApplicationDbContext context,
            IUserAccessOperations userAccess,
            IExcelExportService excelExport )
        {
            _context = context;
            _userAccess = userAccess;
            _mapper = new RoleMapperInfra();
            _excelExport = excelExport;
        }

        public async Task AddAsync(Role entity)
        {
            var roleEntity = _mapper.ToEntityRole(entity);
            _userAccess.SetAudit(roleEntity, AuditOperation.Add);
            await _context.Roles.AddAsync(roleEntity);
            await _context.SaveChangesAsync();
        }
         
        public async Task AssignPermissionsAsync(Guid roleId, IEnumerable<Guid> permissionIds)
        {
            var role = await _context.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null) return;

            var idList = permissionIds.Distinct().ToList();
            role.RolePermissions.Clear();
            foreach (var permissionId in idList)
            {
                role.RolePermissions.Add(new Infrastructure.Data.Entities.Identity.RolePermissionEntity
                {
                    RoleId = role.Id,
                    PermissionId = permissionId
                });
            }

            _userAccess.SetAudit(role, AuditOperation.Update);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ModulePermissions>> GetAllWithPermissionsAsync()
        {
            var entities = await _context.ModulePermissions
                .Include(mp => mp.Permissions)
                .AsNoTracking()
                .Where(r => r.Active)
                .ToListAsync();

            return entities.Select(_mapper.ToDomainModule);
        }

        public async Task DeleteAsync(Guid id)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id);
            if (role is null) return;

            _userAccess.SetAudit(role, AuditOperation.Delete);
            role.Active = false;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();
            if (idList.Count == 0) return;

            var roles = await _context.Roles.Where(r => idList.Contains(r.Id)).ToListAsync();
            foreach (var role in roles)
            {
                _userAccess.SetAudit(role, AuditOperation.Delete);
                role.Active = false;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            var entities = await _context.Roles
                .AsNoTracking()
                .Where(r => r.Active)
                .ToListAsync();

            return entities.Select(_mapper.ToDomainRole);
        }

        public async Task<Role?> GetByIdAsync(Guid id)
        {
            var entity = await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Active && r.Id == id);

            return entity == null ? null : _mapper.ToDomainRole(entity);
        }

        public async Task<Role?> GetByNameAsync(string name)
        {
            var entity = await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Active && r.Name == name);

            return entity == null ? null : _mapper.ToDomainRole(entity);
        }

        public async Task<IEnumerable<Permission>> GetRolePermissionsAsync(Guid roleId)
        {
            var role = await _context.Roles
                .Where(r => r.Active && r.Id == roleId)
                    .Include(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (role == null)
                return Array.Empty<Permission>();

            var permissions = role.RolePermissions
                .Where(rp => rp.Permission != null)
                .Select(rp => rp.Permission!)
                .Select(p => Permission.Create(
                    p.Id,
                    Enum.Parse<PermissionEnum>(p.Code!),
                    p.Description!))
                .ToList();

            return permissions;
        }

        public async Task<IEnumerable<Permission>> GetUserPermissionsAsync()
        {
            var userInfo = _userAccess.GetCurrentUser();

            var roles = await _context.Roles
                .Where(r => r.Active && userInfo.Roles.Contains(r.Name!))
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .ToListAsync();

            var permissions = roles
                .SelectMany(r => r.RolePermissions)
                .Where(rp => rp.Permission != null)
                .Select(rp => rp.Permission!)
                .Distinct()
                .Select(p => Permission.Create(
                    p.Id,
                    Enum.Parse<PermissionEnum>(p.Code!),
                    p.Description!))
                .ToList();

            return permissions;
        }

        public IQueryable<Role> Query()
        {
            return _context.Roles
                .AsNoTracking()
                .Where(r => r.Active)
                .Select(r => _mapper.ToDomainRole(r));
        }

        public async Task UpdateAsync(Role entity)
        {
            var existing = await _context.Roles.FindAsync(entity.Id);

            if (existing != null)
            {
                existing.Name = entity.Name;
                _userAccess.SetAudit(existing, AuditOperation.Update);
                await _context.SaveChangesAsync();
            }
        }

        public Task<byte[]> ExportAsync(IEnumerable<Guid> ids, ExportType exportType)
        {
            throw new NotImplementedException();
        }
    }
}
