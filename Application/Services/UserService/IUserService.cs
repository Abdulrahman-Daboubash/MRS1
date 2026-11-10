using Application.Services.UserService.Dto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.UserService
{
    public interface IUserService
    {
        Task<List<GetUsersDto>> GetUsers(string? name, string? email);
        Task<GetUserDto> GetUserbyId(Guid id);
        Task CreateUser(CreateUserDto input);
        Task UpdateUser(Guid id, UpdateUserDto input);
        Task DeleteUser(Guid id);
    }
}
