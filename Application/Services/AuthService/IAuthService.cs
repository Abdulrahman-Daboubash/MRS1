using Application.Services.AuthService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.AuthService
{
    public interface IAuthService
    {
        Task<LoginResponseDto> Login(LoginRequestDto input);
        Task ChangeUserPasword(ChangeUserPasswordDto input);
        Task<TokenResponseDto?> RefreshToken(RefreshAccessTokenDto input);
        Task LogOut(RefreshTokenDto input);
    }
}
