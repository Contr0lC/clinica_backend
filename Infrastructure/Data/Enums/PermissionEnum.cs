using Infrastructure.Common.Exceptions;

namespace Infrastructure.Data.Enums
{
    public enum PermissionEnum
    {
        INICIO_VER_PAGINA,

        ROLES_VER_PAGINA,
        ROLES_VER_TABLA,
        ROLES_ACCION_CREAR,
        ROLES_ACCION_ACTUALIZAR,
        ROLES_ACCION_ELIMINAR,
        ROLES_ACCION_ASIGNAR_PERMISOS,

        USUARIOS_VER_PAGINA,
        USUARIOS_VER_TABLA,
        USUARIOS_ACCION_CREAR,
        USUARIOS_ACCION_ACTUALIZAR,
        USUARIOS_ACCION_ELIMINAR,

        TIPO_VER_PAGINA,
        TIPO_VER_TABLA,
        TIPO_ACCION_CREAR,
        TIPO_ACCION_ACTUALIZAR,
        TIPO_ACCION_ELIMINAR,

        PRODUCTOS_VER_PAGINA,
        PRODUCTOS_VER_TABLA,
        PRODUCTOS_ACCION_CREAR,
        PRODUCTOS_ACCION_ACTUALIZAR,
        PRODUCTOS_ACCION_ELIMINAR,

        PROVEEDORES_VER_PAGINA,
        PROVEEDORES_VER_TABLA,
        PROVEEDORES_ACCION_CREAR,
        PROVEEDORES_ACCION_ACTUALIZAR,
        PROVEEDORES_ACCION_ELIMINAR
    }

    public static class PermissionEnumExtensions
    {
        public static PermissionEnum ToPermissionEnum(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValueObjectValidationException("El código de permiso es inválido.");

            if (!Enum.TryParse<PermissionEnum>(value, out var result))
                throw new ValueObjectValidationException($"El código de permiso '{value}' no es válido.");

            return result;
        }
    }
}
