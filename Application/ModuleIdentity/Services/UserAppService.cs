using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleIdentity.Models;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Application.ModuleIdentity.Services
{
    public class UserAppService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public UserAppService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task<ApiResult> CreateAsync(CreateUserModel request)
        {
            var nombreUsuario = request.Username?.Trim().ToLowerInvariant() ?? "";
            var nombres = request.FirstName?.Trim() ?? "";
            var apellidos = string.IsNullOrWhiteSpace(request.LastName) ? null : request.LastName.Trim();
            var email = request.Email?.Trim().ToLowerInvariant() ?? "";
            var identification = request.Identification?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(identification))
                throw new EmptyFieldException("identificación");

            if (string.IsNullOrWhiteSpace(email))
                throw new EmptyFieldException("email");

            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new EmptyFieldException("nombre de usuario");

            if (string.IsNullOrWhiteSpace(nombres))
                throw new EmptyFieldException("nombre");

            var existingUserByEmail = await _userRepository.GetByEmailAsync(email);
            if (existingUserByEmail != null)
                throw new UniqueConstraintViolationException("email");

            var existingUserByIdentification = await _userRepository.GetByIdentificationAsync(identification);
            if (existingUserByIdentification != null)
                throw new UniqueConstraintViolationException("identificación");

            var existingByNombreUsuario = await _userRepository.GetByNombreUsuarioAsync(nombreUsuario);
            if (existingByNombreUsuario != null)
                throw new UniqueConstraintViolationException("nombre de usuario");

            var role = await _roleRepository.GetByIdAsync(request.RoleId);
            if (role == null)
                throw new NotFoundException("Rol");

            var entity = new UserEntity
            {
                NombreUsuario = nombreUsuario,
                Identificacion = identification,
                Nombres = nombres,
                Apellidos = apellidos,
                CorreoElectronico = email,
                Telefono = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
                HashContrasena = identification,
                Roles = [new RoleEntity { Id = request.RoleId }]
            };

            await _userRepository.AddAsync(entity);
            return new ApiResult(201, "Usuario creado exitosamente. La contraseña inicial es el número de cédula.");
        }

        public async Task<ApiResult<PagedResult<UserDto>>> GetPagedAsync(PagedRequest<UserListFilter> request)
        {
            var repoRequest = new PagedRequest<string>
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Filter = request.Filter?.Search?.Trim()
            };
            var page = await _userRepository.GetPagedAsync(repoRequest);

            var result = new PagedResult<UserDto>
            {
                Items = page.Items.Select(MapToDto).ToList(),
                Total = page.Total,
                Page = page.Page,
                PageSize = page.PageSize
            };

            var message = result.Items.Any()
                ? "Lista de usuarios"
                : "No existen usuarios registrados";

            return new ApiResult<PagedResult<UserDto>>(200, result, message);
        }

        public async Task<ApiResult<UserDto>> GetByIdAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Usuario");

            return new ApiResult<UserDto>(200, MapToDto(user), "Usuario encontrado");
        }

        public async Task<ApiResult> UpdateAsync(UpdateUserModel request)
        {
            var existing = await _userRepository.GetByIdAsync(request.Id);
            if (existing == null)
                throw new NotFoundException("Usuario");

            var nombres = request.FirstName != null
                ? request.FirstName.Trim()
                : existing.Nombres!;

            string? apellidos = existing.Apellidos;
            if (request.LastName != null)
            {
                apellidos = string.IsNullOrWhiteSpace(request.LastName)
                    ? null
                    : request.LastName.Trim();
            }

            var correo = existing.CorreoElectronico!;
            if (request.Email != null)
            {
                correo = request.Email.Trim().ToLowerInvariant();
            }

            if (correo != existing.CorreoElectronico)
            {
                var existingUserByEmail = await _userRepository.GetByEmailAsync(correo);
                if (existingUserByEmail != null && existingUserByEmail.Id != existing.Id)
                    throw new UniqueConstraintViolationException("email");
            }

            var nombreUsuario = existing.NombreUsuario!;
            if (request.Username != null)
            {
                nombreUsuario = request.Username.Trim().ToLowerInvariant();
                if (nombreUsuario != existing.NombreUsuario)
                {
                    var other = await _userRepository.GetByNombreUsuarioAsync(nombreUsuario);
                    if (other != null && other.Id != existing.Id)
                        throw new UniqueConstraintViolationException("nombre de usuario");
                }
            }

            string? telefono = existing.Telefono;
            if (request.Phone != null)
            {
                telefono = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
            }

            List<RoleEntity> roles;
            if (request.RoleId is long roleId)
            {
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                    throw new NotFoundException("Rol");

                roles = [new RoleEntity { Id = roleId }];
            }
            else
            {
                roles = existing.Roles.Select(r => new RoleEntity { Id = r.Id }).ToList();
            }

            var entity = new UserEntity
            {
                Id = existing.Id,
                NombreUsuario = nombreUsuario,
                Identificacion = existing.Identificacion,
                Nombres = nombres,
                Apellidos = apellidos,
                CorreoElectronico = correo,
                Telefono = telefono,
                Roles = roles
            };

            await _userRepository.UpdateAsync(entity);
            return new ApiResult(200, "Usuario actualizado correctamente.");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            await _userRepository.DeleteAsync(id);
            return new ApiResult(200, "Usuario eliminado correctamente.");
        }

        private static UserDto MapToDto(UserEntity u)
        {
            var role = u.Roles.FirstOrDefault();
            return new UserDto
            {
                Id = u.Id,
                Username = u.NombreUsuario,
                Identification = u.Identificacion,
                FirstName = u.Nombres,
                LastName = u.Apellidos,
                Email = u.CorreoElectronico,
                Phone = u.Telefono,
                Role = role != null ? new RoleDto { Id = role.Id, Name = role.Nombre ?? "" } : null
            };
        }
    }
}
