using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.UserService.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly ICurrentUserSevice _currentUser;
        public UserService(IGenericRepository<User> userRepository , ICurrentUserSevice currentUser)
        {
            _userRepository = userRepository;
            _currentUser = currentUser;
        }

        public async Task CreateUser(CreateUserDto input)
        {
            if (await _userRepository.GetAll().AnyAsync(x => x.Email == input.Email.ToLower().Trim()))
            {
                throw new Exception("Email Already Exist");
            }
            if (await _userRepository.GetAll().AnyAsync(x => x.PhoneNumber == input.PhoneNumber.Trim()))
            {
                throw new Exception("Phone Number Already Exist");
            }

            var data = new User
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                Email = input.Email.ToLower().Trim(),
                PhoneNumber = input.PhoneNumber.Trim(),
                Location = input.Location?.ToLower().Trim(),
                RoleId = input.RoleId,
            };

            var passwordHasher = new PasswordHasher<User>();
            data.Password = passwordHasher.HashPassword(data, input.Password);

            await _userRepository.InsertAsync(data);
            await _userRepository.SaveChangesAsync();
        }

        public async Task DeleteUser(Guid id)
        {
            
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null) 
            {
                throw new Exception("User Not Found");
            }
            _userRepository.Delete(user);
            await _userRepository.SaveChangesAsync();
        }

        public async Task<GetUserDto> GetUserbyId(Guid id)
        {
            if(_currentUser.UserId != id && _currentUser.Role != "Admin")
            {
                throw new UnauthorizedAccessException();
            }

            var data = await _userRepository.GetByIdAsync(id);

            if (data == null)
            {
                throw new Exception("User Not Found");
            }

            var result = new GetUserDto()
            {
                Id = data.Id,
                Name = data.Name,
                Email = data.Email,
                PhoneNumber = data.PhoneNumber,
                Location = data.Location,
                RoleId = data.RoleId
            };

            return result;
        }

        public async Task<List<GetUsersDto>> GetUsers(string? name, string? email)
        {
            name = !string.IsNullOrEmpty(name) ? name.ToLower().Trim() : null;
            email = !string.IsNullOrEmpty(email) ? email.ToLower().Trim() : null;

            //Excplcit loading --> Homework
            //Lazy Loading --> Homework
            //Eager Loading
            var users = _userRepository.GetAll();

            if (name != null)
            {
                users = users.Where(x => x.Name.ToLower().Trim().Contains(name));
            }
            if (email != null)
            {
                users = users.Where(x => x.Email.ToLower().Trim().Contains(email));
            }

            users = users.Include(x => x.role);

            var result = users.Select(data => new GetUsersDto
            {
                Id = data.Id,
                Name = data.Name,
                Email = data.Email,
                PhoneNumber = data.PhoneNumber,
                Location = data.Location,
                RoleName = data.role.Name
            }).ToList();

            return result;
        }

        public async Task UpdateUser(Guid id, UpdateUserDto input)
        {

            if (_currentUser.UserId != id && _currentUser.Role != "Admin")
            {
                throw new UnauthorizedAccessException();
            }

            if (await _userRepository.GetAll().AnyAsync(x => x.Email == input.Email.ToLower().Trim() && x.Id != id))
            {
                throw new Exception("Email Already Exist");
            }
            if (await _userRepository.GetAll().AnyAsync(x => x.PhoneNumber == input.PhoneNumber.Trim() && x.Id != id))
            {
                throw new Exception("Phone Number Already Exist");
            }

            var x = "string";

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                throw new Exception("User Not Found");
            }

            if (input.Name != x)
            {
                user.Name = input.Name;
            }/*else
            {
                user.Name = user.Name;
            }*/

            if (input.Email != x)
            {
                user.Email = input.Email;
            }/* else
            {
                user.Email = user.Email;
            }*/

            if (input.PhoneNumber != x)
            {
                user.PhoneNumber = input.PhoneNumber;
            }/*else
            {
                user.PhoneNumber = user.PhoneNumber;
            }*/

            if (input.Location != x)
            {
                user.Location = input.Location;
            }/*else
            {
                user.Location = user.Location;
            }*/

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();
        }
    }
}
