using GameFinalApp.Models;
using GameFinalApp.ViewModels.Account;
using Microsoft.AspNetCore.Identity;

namespace GameFinalApp.Helpers
{
    public class DbContextInitializer
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AdminVM _admin;
        private readonly IConfiguration _configuration;

        public DbContextInitializer(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;

            _admin = _configuration.GetRequiredSection("AdminSettings").Get<AdminVM>() ?? new();
        }

        public async Task InitializeDb()
        {
            await CreateRoles();
            await CreateAdmin();
        }
        public async Task CreateRoles()
        {
            await _roleManager.CreateAsync(new IdentityRole()
            {
                Name = "Member"
            });
            await _roleManager.CreateAsync(new IdentityRole()
            {
                Name = "Admin"
            });

        }
        public async Task CreateAdmin()
        {
            AppUser admin = new()
            {
                UserName = _admin.UserName,
                Email = _admin.Email
            };
            var result = await _userManager.CreateAsync(admin, _admin.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}