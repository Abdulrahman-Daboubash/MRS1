using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.AuthService.Dto
{
    public class LoginResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Location { get; set; }
        public string RolaName { get; set; }
        public SystemRole RoleCode { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
