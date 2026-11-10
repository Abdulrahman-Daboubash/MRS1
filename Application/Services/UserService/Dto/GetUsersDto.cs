using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.UserService.Dto
{
    public class GetUsersDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Location { get; set; }
        public string RoleName { get; set; }
    }
}
