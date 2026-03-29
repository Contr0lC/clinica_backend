using Domain.ModuleIdentity.Users.Models;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Mappers.Identity
{
    public class UserMapperInfra
    {
        private readonly RoleMapperInfra _roleMapper;

        public UserMapperInfra(RoleMapperInfra roleMapper)
        {
            _roleMapper = roleMapper;
        }

        public User ToDomain(UserEntity user)
        {
            var domainUser = User.Create(
                user.Id,
                user.Identificacion!,
                user.FirstName!,
                user.LastName!,
                user.Email!,
                user.Phone!
            );

            if (user.Roles != null && user.Roles.Any())
            {
                foreach (var role in user.Roles)
                {
                    domainUser.AssignRole(_roleMapper.ToDomainRole(role));
                }
            }

            return domainUser;
        }

        public UserEntity ToEntity(User domain)
        {
            return new UserEntity
            {
                Id = domain.Id,
                FirstName = domain.FirstName.Value,
                LastName = domain.LastName?.Value,
                Email = domain.Email.Value,
                Identificacion = domain.Identification.Value,
                Phone = domain.Phone?.Value,
            };
        }

        public void UpdateEntity(User domain, UserEntity entity)
        {
            entity.FirstName = domain.FirstName.Value;
            entity.LastName = domain.LastName?.Value;
            entity.Email = domain.Email.Value;
            entity.Identificacion = domain.Identification.Value;
            entity.Phone = domain.Phone?.Value;
        }
    }
}