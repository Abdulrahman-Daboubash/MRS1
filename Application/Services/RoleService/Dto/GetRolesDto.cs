using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RoleService.Dto
{
    public class GetRolesDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public SystemRole Code { get; set; }
    }
}
