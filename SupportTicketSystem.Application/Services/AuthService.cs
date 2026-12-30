using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;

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

        public UserDto? Register(RegisterDto registerDto)
        {
            var email = registerDto.Email.Trim();

            if (_userRepository.EmailExists(email) || _userRepository.EmailAccountExists(email))
            {
                return null;
            }

            var user = new User(
                firstName: registerDto.FirstName,
                lastName: registerDto.LastName,
                handle: registerDto.Handle,
                email: email,
                phone: registerDto.Phone!
            );

            user.SetRole(UserRole.Customer);

            var userDto = user.ToDto();

            var passwordHash = _passwordHasher.Hash(userDto, registerDto.Password);

            var account = new Account(user.Id, AccountProvider.Email, email, passwordHash);

            _userRepository.CreateUserWithAccount(user, account);

            return userDto;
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
