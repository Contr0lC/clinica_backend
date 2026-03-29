using MediatR;
using Shared.Responses;
using Domain.Shared.Events;
using Application.Shared.Utils;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;
using Domain.ModuleIdentity.Authentication.Events;
using Domain.ModuleIdentity.Authentication.Repositories;
using Application.ModuleIdentity.Authentication.Mappers;

namespace Application.ModuleIdentity.Authentication.Commands.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ApiResult>
    {
        private readonly IAuthenticationRepository _authRepository;
        private readonly IUserRepository _userRepository;
        private readonly AuthenticationMapperApp _mapper;
        private readonly IEventPublisher<ForgotPasswordEvent> _publisher;

        public ForgotPasswordCommandHandler(
            IAuthenticationRepository authRepository,
            IUserRepository userRepository,
            AuthenticationMapperApp mapper,
            IEventPublisher<ForgotPasswordEvent> publisher)
        {
            _authRepository = authRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _publisher = publisher;
        }

        public async Task<ApiResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var userExists = await _userRepository.GetByIdentificationAsync(request.Identification!)
                ?? throw new BusinessRuleViolationException("El número de identificación proporcionado no está registrado.");
            var forgot = _mapper.ToDomainForgot(userExists);
            await _authRepository.ForgotPasswordAsync(forgot);

            var forgotEvent = _mapper.ToEventForgot(userExists, forgot.Token);
            _ = EmailUtils<ForgotPasswordEvent>.SendEmailsCreateAsync(_publisher, forgotEvent);

            return new ApiResult(200, $"Se ha enviado un enlace de recuperación a: {userExists.Email.Value}");
        }
    }
}