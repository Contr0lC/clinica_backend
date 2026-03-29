using System;
using Domain.Shared.Exceptions;

namespace Domain.ModuleIdentity.Roles.Enums
{
    public enum PermissionEnum
    {
        HOME_VIEW_PAGE,

        ROLES_VIEW_PAGE,
        ROLES_VIEW_TABLE,
        ROLES_ACTION_CREATE,
        ROLES_ACTION_UPDATE,
        ROLES_ACTION_DELETE,
        ROLES_ACTION_ASSIGN_PERMISSIONS,

        USERS_VIEW_PAGE,
        USERS_VIEW_TABLE,
        USERS_VIEW_INACTIVE_TABLE,
        USERS_ACTION_CREATE,
        USERS_ACTION_UPDATE,
        USERS_ACTION_DELETE,
        USERS_ACTION_REACTIVATE,
        USERS_EXPORT
    }

    public static class PermissionEnumExtensions
    {
        public static PermissionEnum ToPermissionEnum(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValueObjectValidationException("El código de permiso es inválido.");

            if (!Enum.TryParse<PermissionEnum>(value, out var result))
                throw new ValueObjectValidationException(
                    $"El código de permiso '{value}' no es válido."
                );

            return result;
        }
    }
}
