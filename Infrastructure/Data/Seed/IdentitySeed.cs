using Infrastructure.Data.Enums;

namespace Infrastructure.Data.Seed
{
    public static class IdentitySeed
    {
        public record SeedPermission(PermissionEnum Code, string Description, int DisplayOrder);

        public record SeedModule(string ModuleKey, string Description, SeedPermission[] Permissions);

        public static readonly SeedModule InicioModule = new(
            "Inicio",
            "Pantalla principal y acceso general del sistema",
            [
                new SeedPermission(PermissionEnum.INICIO_VER_PAGINA, "Ver página principal", 1)
            ]);

        public static readonly SeedModule RolesModule = new(
            "Roles",
            "Gestión de identidad, roles y permisos del sistema",
            [
                new SeedPermission(PermissionEnum.ROLES_VER_PAGINA, "Módulo Roles", 1),
                new SeedPermission(PermissionEnum.ROLES_VER_TABLA, "Tabla Roles", 2),
                new SeedPermission(PermissionEnum.ROLES_ACCION_CREAR, "Crear rol", 3),
                new SeedPermission(PermissionEnum.ROLES_ACCION_ACTUALIZAR, "Actualizar rol", 4),
                new SeedPermission(PermissionEnum.ROLES_ACCION_ELIMINAR, "Eliminar rol", 5),
                new SeedPermission(PermissionEnum.ROLES_ACCION_ASIGNAR_PERMISOS, "Asignar permisos", 6)
            ]);

        public static readonly SeedModule UsuariosModule = new(
            "Usuarios",
            "Gestión y administración de usuarios del sistema",
            [
                new SeedPermission(PermissionEnum.USUARIOS_VER_PAGINA, "Módulo Usuarios", 1),
                new SeedPermission(PermissionEnum.USUARIOS_VER_TABLA, "Tabla Usuarios", 2),
                new SeedPermission(PermissionEnum.USUARIOS_ACCION_CREAR, "Crear usuario", 3),
                new SeedPermission(PermissionEnum.USUARIOS_ACCION_ACTUALIZAR, "Actualizar usuario", 4),
                new SeedPermission(PermissionEnum.USUARIOS_ACCION_ELIMINAR, "Eliminar usuario", 5)
            ]);

        public static readonly SeedModule CategoriaModule = new(
            "Categoria",
            "Catálogo: Categoria",
            [
                new SeedPermission(PermissionEnum.CATEGORIA_VER_PAGINA, "Ver página: Categoria", 1),
                new SeedPermission(PermissionEnum.CATEGORIA_VER_TABLA, "Tabla categorias", 2),
                new SeedPermission(PermissionEnum.CATEGORIA_ACCION_CREAR, "Crear categoria", 3),
                new SeedPermission(PermissionEnum.CATEGORIA_ACCION_ACTUALIZAR, "Actualizar categoria", 4),
                new SeedPermission(PermissionEnum.CATEGORIA_ACCION_ELIMINAR, "Eliminar categoria", 5)
            ]);

        public static readonly SeedModule ProductosModule = new(
            "Productos",
            "Productos y fichas de producto",
            [
                new SeedPermission(PermissionEnum.PRODUCTOS_VER_PAGINA, "Ver página: Producto", 1),
                new SeedPermission(PermissionEnum.PRODUCTOS_VER_TABLA, "Tabla productos y fichas", 2),
                new SeedPermission(PermissionEnum.PRODUCTOS_ACCION_CREAR, "Crear producto o ficha", 3),
                new SeedPermission(PermissionEnum.PRODUCTOS_ACCION_ACTUALIZAR, "Actualizar producto o ficha", 4),
                new SeedPermission(PermissionEnum.PRODUCTOS_ACCION_ELIMINAR, "Eliminar producto o ficha", 5)
            ]);

        public static readonly SeedModule ProveedoresModule = new(
            "Proveedores",
            "Proveedores",
            [
                new SeedPermission(PermissionEnum.PROVEEDORES_VER_PAGINA, "Ver página: Proveedores", 1),
                new SeedPermission(PermissionEnum.PROVEEDORES_VER_TABLA, "Tabla proveedores", 2),
                new SeedPermission(PermissionEnum.PROVEEDORES_ACCION_CREAR, "Crear proveedor", 3),
                new SeedPermission(PermissionEnum.PROVEEDORES_ACCION_ACTUALIZAR, "Actualizar proveedor", 4),
                new SeedPermission(PermissionEnum.PROVEEDORES_ACCION_ELIMINAR, "Eliminar proveedor", 5)
            ]);

        public static readonly SeedModule[] AllModules =
        [
            InicioModule,
            RolesModule,
            UsuariosModule,
            CategoriaModule,
            ProductosModule,
            ProveedoresModule
        ];

        public static IEnumerable<string> GetRoleNames()
        {
            yield return "ADMIN";
            yield return "GENERAL";
        }
    }
}
