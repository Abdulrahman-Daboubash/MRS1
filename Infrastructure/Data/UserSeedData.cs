using Domain.Entities;
using Domain.Enums;
using Infrastructre.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public static class UserSeedData
    {
        public static void UserSeed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!context.Roles.Any())
            {
                var roles = new List<Role>
                {
                    new Role { Name = SystemRole.Admin.ToString(), Code = SystemRole.Admin },
                    new Role { Name = SystemRole.Employee.ToString(), Code = SystemRole.Employee },
                    new Role { Name = SystemRole.Technician.ToString(), Code = SystemRole.Technician }
                };
                context.Roles.AddRange(roles);
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var adminRoleId = context.Roles.FirstOrDefault(r => r.Code == SystemRole.Admin).Id;
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Name = "Admin User",
                    Email = "admin@ims.com",
                    PhoneNumber = "00962795213723",
                    Location = "Maneger Office",
                    RoleId = adminRoleId
                };

                var passwordHasher = new PasswordHasher<User>();
                user.Password = passwordHasher.HashPassword(user, "Admin@123");

                context.Users.Add(user);
                context.SaveChanges();
            }
        }
    }
}
