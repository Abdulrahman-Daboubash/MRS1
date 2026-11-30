using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.CurrentUserService
{
    public interface ICurrentUserSevice
    {
        public Guid? UserId { get; }
        public string? Name { get; }
        public string? Email { get; }
        public string? PhoneNumber { get; }
        public string? Role { get; }
        public string? Location { get; }
    }
}
