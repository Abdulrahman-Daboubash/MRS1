using Application.Services.RoleService.Dto;
using Application.Services.UserService.Dto;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RoleService
{
    public interface IRoleService
    {
        Task<List<GetRolesDto>> GetRoles(string? name);
        Task<GetRolesDto> GetRolebyId(Guid id);
    }
}
