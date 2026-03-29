using Infrastructure.Data.Entities.Identity;
using Domain.ModuleIdentity.Authentication.Models;

namespace Infrastructure.Data.Mappers.Identity
{
    public class AuthenticationMapperInfra
    {
        public ForgotPasswordEntity ToEntityForgot(ForgotPassword domain)
        {
            return new ForgotPasswordEntity
            {
                Id = Guid.NewGuid(),
                UserId = domain.UserId,
                Token = domain.Token,
                ExpirationDate = domain.ExpirationDate,
                Active = true
            };
        }

        public ForgotPassword ToDomainForgot(ForgotPasswordEntity entity)
        {
            return ForgotPassword.Create(entity.UserId, entity.Token!, entity.ExpirationDate);            
        }
    }
}
