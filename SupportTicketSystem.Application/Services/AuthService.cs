using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;

namespace SupportTicketSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public AuthResponseDto? Login(LoginDto loginDto)
        {
            var account = _userRepository.GetEmailAccount(loginDto.Email.Trim());

            if (account is null)
                return null;

            var user = _userRepository.GetUserById(account.UserId);

            if (user is null)
            {
                return null;
            }

            var userDto = user.ToDto();

            var userAuthorized = _passwordHasher.VerifyPassword(userDto, loginDto.Password, account.PasswordHash);

            if (userAuthorized)
            {
                var (token, expiryTime) = _tokenService.GetToken(user.ToDto());

                return new AuthResponseDto
                {
                    AccessToken = token,
                    ExpiryAt = expiryTime,
                    UserDto = userDto
                };
            }

            return null;
        }
    }
}
