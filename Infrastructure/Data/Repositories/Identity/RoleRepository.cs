using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Exceptions;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Infrastructure.Data.Repositories.Identity
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public RoleRepository(
            ApplicationDbContext context,
            IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<RoleEntity> AddAsync(RoleEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.Roles.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task AssignPermissionsAsync(long roleId, IEnumerable<long> permissionIds)
        {
            var role = await _context.Roles
                .Include(r => r.PermisosRol)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null) return;

            var idList = permissionIds.Distinct().ToList();
            role.PermisosRol.Clear();
            foreach (var permissionId in idList)
            {
                role.PermisosRol.Add(new RolePermissionEntity
                {
                    RolId = role.Id,
                    PermisoId = permissionId
                });
            }

            _userAccess.SetAudit(role, AuditOperation.Update);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ModulePermissionsEntity>> GetAllWithPermissionsAsync()
        {
            return await _context.ModulePermissions
                .Include(mp => mp.Permisos)
                .AsNoTracking()
                .Where(r => r.Activo)
                .ToListAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id);
            if (role is null) return;

            _userAccess.SetAudit(role, AuditOperation.Delete);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RoleEntity>> GetAllAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .Where(r => r.Activo)
                .ToListAsync();
        }

        public async Task<RoleEntity?> GetByIdAsync(long id)
        {
            return await _context.Roles
                .Include(r => r.PermisosRol)
                .ThenInclude(rp => rp.Permiso)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Activo && r.Id == id);
        }

        public async Task<RoleEntity?> GetByNameAsync(string name)
        {
            return await _context.Roles
                .Include(r => r.PermisosRol)
                .ThenInclude(rp => rp.Permiso)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Activo && r.Nombre == name);
        }

        public async Task<IEnumerable<PermissionEntity>> GetRolePermissionsAsync(long roleId)
        {
            var role = await _context.Roles
                .Where(r => r.Activo && r.Id == roleId)
                .Include(r => r.PermisosRol)
                .ThenInclude(rp => rp.Permiso)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (role == null)
                return Array.Empty<PermissionEntity>();

            return role.PermisosRol
                .Where(rp => rp.Permiso != null)
                .Select(rp => rp.Permiso!)
                .ToList();
        }

        public async Task<IEnumerable<PermissionEntity>> GetUserPermissionsAsync()
        {
            var userInfo = _userAccess.GetCurrentUser();

            var roles = await _context.Roles
                .Where(r => r.Activo && userInfo.Roles.Contains(r.Nombre!))
                .Include(r => r.PermisosRol)
                .ThenInclude(rp => rp.Permiso)
                .AsNoTracking()
                .ToListAsync();

            return roles
                .SelectMany(r => r.PermisosRol)
                .Where(rp => rp.Permiso != null)
                .Select(rp => rp.Permiso!)
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .ToList();
        }

        public async Task<RoleEntity?> UpdateAsync(RoleEntity entity)
        {
            var existing = await _context.Roles.FindAsync(entity.Id);

            if (existing == null)
                return null;

            existing.Nombre = entity.Nombre;
            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

    }
}
