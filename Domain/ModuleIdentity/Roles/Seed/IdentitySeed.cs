using Domain.ModuleIdentity.Roles.Enums;
using Domain.ModuleIdentity.Roles.Models;
using Domain.ModuleIdentity.Roles.Builder;
using Domain.ModuleIdentity.Roles.Services;

namespace Domain.ModuleIdentity.Roles.Seed
{
    public static class IdentitySeed
    {
        #region Roles

        public static readonly Role Admin = Role.Create(Guid.Parse("63de3d19-c8e2-4038-8ee8-36e255258c58"), "ADMIN");
        public static readonly Role General = Role.Create(Guid.Parse("dc2ce0a7-5ccf-4fec-8aec-9057f49dd84e"), "GENERAL");
        
        public static IEnumerable<Role> GetRoles()
        {
            return new List<Role> { Admin, General };
        }

        #endregion

        #region Modules

        public static readonly ModulePermissions HomeModule =
           new ModulePermissionsBuilder()
               .WithModule("Home")
               .WithDescription("Pantalla principal y acceso general del sistema")
               .AddPermissions(
                   [
                       new PermissionBuilder().WithCode(PermissionEnum.HOME_VIEW_PAGE)                      .WithDescription("Ver página principal (Home)") .WithDisplayOrder(1).Build(),
                   ]
               )
               .Build();

        public static readonly ModulePermissions RolesModule =
            new ModulePermissionsBuilder()
                .WithModule("Roles")
                .WithDescription("Gestión de identidad, roles y permisos del sistema")
                .AddPermissions(
                    [
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_VIEW_PAGE)                    .WithDescription("Módulo Roles")                .WithDisplayOrder(1).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_VIEW_TABLE)                   .WithDescription("Tabla Roles")                 .WithDisplayOrder(2).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_ACTION_CREATE)                .WithDescription("Crear Rol")                   .WithDisplayOrder(3).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_ACTION_UPDATE)                .WithDescription("Actualizar Rol")              .WithDisplayOrder(4).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_ACTION_DELETE)                .WithDescription("Eliminar Rol")                .WithDisplayOrder(5).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.ROLES_ACTION_ASSIGN_PERMISSIONS)    .WithDescription("Asignar Permisos")            .WithDisplayOrder(6).Build()
                    ]
                )
                .Build();

        public static readonly ModulePermissions UsersModule =
            new ModulePermissionsBuilder()
                .WithModule("Users")
                .WithDescription("Gestión y administración de usuarios del sistema")
                .AddPermissions(
                    [
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_VIEW_PAGE)                    .WithDescription("Módulo Usuarios")             .WithDisplayOrder(1).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_VIEW_TABLE)                   .WithDescription("Tabla Usuarios")              .WithDisplayOrder(2).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_ACTION_CREATE)                .WithDescription("Crear Usuario")               .WithDisplayOrder(3).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_ACTION_UPDATE)                .WithDescription("Actualizar Usuario")          .WithDisplayOrder(4).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_ACTION_DELETE)                .WithDescription("Eliminar Usuario")            .WithDisplayOrder(5).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_VIEW_INACTIVE_TABLE)          .WithDescription("Tabla Usuarios Inactivos")    .WithDisplayOrder(6).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_ACTION_REACTIVATE)            .WithDescription("Reactivar Usuario")           .WithDisplayOrder(7).Build(),
                        new PermissionBuilder().WithCode(PermissionEnum.USERS_EXPORT)                       .WithDescription("Exportar Usuarios")           .WithDisplayOrder(8).Build()
                    ]
                )
                .Build();

        #endregion

        public static readonly ModulePermissions[] AllModules =
        [
            HomeModule,
            RolesModule,
            UsersModule
        ];

        public static IEnumerable<Guid> AdminPermissionIds =>
            AllModules.SelectMany(m => m.Permissions).Select(p => p.Id);

        static IdentitySeed()
        {
            var rolePermissionService = new RolePermissionService();
            var allPermissions = AllModules.SelectMany(m => m.Permissions).ToList();
            rolePermissionService.GrantPermissions(Admin, allPermissions);
        }
    }
}
