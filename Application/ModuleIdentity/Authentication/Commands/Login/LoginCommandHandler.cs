using Application.ModuleIdentity.Authentication.Mappers;
using Application.ModuleIdentity.Authentication.Validators;
using Domain.ModuleIdentity.Authentication.Repositories;
using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Authentication.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResult<string>>
    {
        private readonly IAuthenticationRepository _repository;
        private readonly AuthenticationMapperApp _mapper;

        public LoginCommandHandler(
            IAuthenticationRepository repository,
            AuthenticationMapperApp mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ApiResult<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var credentials = _mapper.ToDomainCredentials(request);
            var token = await _repository.AuthenticateAsync(credentials);
            return new ApiResult<string>(200, token, "Inicio de sesión exitoso");
        }
    }
}
