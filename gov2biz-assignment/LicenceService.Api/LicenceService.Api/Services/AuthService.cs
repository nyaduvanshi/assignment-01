using LicenceService.Api.DTOS;
using LicenceService.Api.Helpers;
using LicenceService.Api.Repositories;

namespace LicenceService.Api.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtTokenGenerator _jwt;

        public AuthService(IUserRepository userRepo, IJwtTokenGenerator jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.ValidateUserAsync(request.UserName, request.Password);
            if (user == null) return null;

            var token = _jwt.GenerateToken(user, out DateTime expiresAt);

            return new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                Role = user.Role,
                TenantId = user.TenantId
            };
        }
    }
}
