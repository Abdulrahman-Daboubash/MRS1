using Application.Repositories;
using Application.Services.RoleService.Dto;
using Application.Services.UserService.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RoleService
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _roleRepository;

        public RoleService (IGenericRepository<Role> roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<GetRolesDto> GetRolebyId(Guid id)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if(role == null)
            {
                throw new Exception("Role not found");
            }

            var result = new GetRolesDto
            {
                Id = role.Id,
                Name = role.Name,
                Code = role.Code
            };

            return result;
            
        }

        public async Task<List<GetRolesDto>> GetRoles(string? name)
        {
            name = !string.IsNullOrEmpty(name) ? name.ToLower().Trim() : null;

            var data = _roleRepository.GetAll();

            if(name != null)
            {
                data = data.Where(x => x.Name.ToLower().Trim() == name);
            }

            var result = data.Select(x => new GetRolesDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code
            }).ToList();

            return result;
            
        }
    }
}
