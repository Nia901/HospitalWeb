using Data_Hospital.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital.Configurations
{
    public static class IdentitySeeder//"Hosp!2026_T"
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Admin", "Doctor", "Patient" };
            foreach (var item in roles)
            {
                if(!await roleManager.RoleExistsAsync(item))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(item));
                }
            }
        }
        public static async Task SeedAdminAsync(
            UserManager<User>userManager,string password)
        {
            var adminUserName = "admin";
            var adminEmail = "admin@admin.com";
            var user = await userManager.FindByNameAsync(adminUserName);
            if (user == null)
            {
                user = new User
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    FirstName = adminUserName,
                    LastName = adminUserName
                };
                var result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    throw new Exception("Admin creation failed");
                }

                var roleResult = await userManager.AddToRoleAsync(user, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Admin role assignment failed");
                }


            }
            else if(!await userManager.IsInRoleAsync(user, "Admin"))
            {
                throw new Exception("Username is already taken");
            }
        }
    }
}
