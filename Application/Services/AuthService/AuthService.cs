using Application.Repositories;
using Application.Services.AuthService.Dto;
using Application.Services.CurrentUserService;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IGenericRepository<Token> _tokenRepository;
        private readonly ICurrentUserSevice _currentUser;


        public AuthService (IGenericRepository<User> userRepository , IConfiguration configuration , IGenericRepository<Token> tokenRepository , ICurrentUserSevice currentUser)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _tokenRepository = tokenRepository;
            _currentUser = currentUser;
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var jwtSection = _configuration.GetSection("Jwt");

            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,   
                ValidateLifetime = false,          
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]))
            };

            try
            {
                return new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
            }
            catch
            {
                return null;
            }
        }

        public async Task<LoginResponseDto> Login(LoginRequestDto input)
        {

            var user = await _userRepository.GetAll().Include(x => x.role).FirstOrDefaultAsync(x => x.Email.ToLower().Trim() == input.UserName.ToLower().Trim() || x.PhoneNumber.Trim() == input.UserName.Trim());

            if (user == null)
            {
                throw new Exception("Username OR Password invalid");
            }

            var passwordHasher = new PasswordHasher<User>();
            var hashPassword = passwordHasher.VerifyHashedPassword(user, user.Password ,input.Password);

            if (hashPassword == PasswordVerificationResult.Failed)
            {
                throw new Exception("Username OR Password invalid");
            }

            var accessToken = await GenrateAccessToken(user);
            var refreshToken =  GenerateRefreshToken();

            await _tokenRepository.InsertAsync(new Token
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenStr = refreshToken,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
            });

            await _tokenRepository.SaveChangesAsync();

            var result = new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Location = user.Location,
                RolaName = user.role.Name,
                RoleCode = user.role.Code,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            return result;
        }

        private async Task<string> GenrateAccessToken(User user)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier , user.Id.ToString()),
                new Claim(ClaimTypes.Name , user.Name),
                new Claim(ClaimTypes.Email , user.Email),
                new Claim(ClaimTypes.MobilePhone , user.PhoneNumber),
                new Claim(ClaimTypes.Role , user.role.Name)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(3),
                Issuer = jwtSection["Issuer"],
                Audience = jwtSection["Audience"],
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };
            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var random = new byte[64];
            RandomNumberGenerator.Fill(random);
            return Convert.ToBase64String(random);
        }

        public async Task ChangeUserPasword(ChangeUserPasswordDto input)
        {
            var userId = _currentUser.UserId;
            var user = await _userRepository.GetByIdAsync(userId.Value);

            var passwordHasher = new PasswordHasher<User>();
            var hashPassword = passwordHasher.VerifyHashedPassword(user, user.Password, input.CurrentPassword);

            if (hashPassword == PasswordVerificationResult.Failed)
            {
                throw new Exception("Current Password invalid");
            }

            if (input.NewPassword != input.ConfirmNewPassword)
            {
                throw new Exception("Confirm Password Not Matches");
            }

            user.Password = passwordHasher.HashPassword(user, input.NewPassword);

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        public async Task LogOut(RefreshTokenDto input)
        {
            var refreshToken = await _tokenRepository.GetAll().FirstOrDefaultAsync(x => x.TokenStr == input.refreshToken && x.UserId == _currentUser.UserId.Value);

            if(refreshToken == null)
            {
                return;
            }

            _tokenRepository.Delete(refreshToken);
            await _tokenRepository.SaveChangesAsync();
        }

        public async Task<TokenResponseDto?> RefreshToken(RefreshAccessTokenDto input)
        {
            var expiredAccessToken = GetPrincipalFromExpiredToken(input.AccessToken);
            var userId = expiredAccessToken?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId , out var tokenId))
            {
                return null;
            }

            var refreshToken = await _tokenRepository.GetAll().FirstOrDefaultAsync(x => x.TokenStr == input.RefreshToken && x.UserId == tokenId && x.ExpiryDate > DateTime.UtcNow);

            if (refreshToken == null)
            {
                return null;
            }

            var user = await _userRepository.GetAll().Include(x => x.role).FirstOrDefaultAsync(x => x.Id == tokenId);

            if (user == null)
            {
                return null;
            }

            var newAccessToken = await GenrateAccessToken(user);

            refreshToken.TokenStr = GenerateRefreshToken();
            refreshToken.ExpiryDate = DateTime.UtcNow.AddDays(7);

            await _tokenRepository.UpdateAsync(refreshToken);
            await _tokenRepository.SaveChangesAsync();

            var result = new TokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = refreshToken.TokenStr
            };

            return result;
        }
    }
}
