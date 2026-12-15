using Microsoft.AspNetCore.Identity;
using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public interface IAuthService
    {
        public Task<IdentityResult> RegisterAsync(RegisterDto dto);
        public Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }
}
