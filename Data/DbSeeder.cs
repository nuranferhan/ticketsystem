using Microsoft.AspNetCore.Identity;
using TicketSystem.Models;

namespace TicketSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "SupportAgent", "Customer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@ticketsystem.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sistem Yoneticisi",
                    Department = "IT",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            var agentEmail = "agent@ticketsystem.com";
            if (await userManager.FindByEmailAsync(agentEmail) == null)
            {
                var agent = new ApplicationUser
                {
                    UserName = agentEmail,
                    Email = agentEmail,
                    FullName = "Destek Uzmani",
                    Department = "Destek",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(agent, "Agent123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(agent, "SupportAgent");
                }
            }

            var customerEmail = "musteri@ticketsystem.com";
            if (await userManager.FindByEmailAsync(customerEmail) == null)
            {
                var customer = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    FullName = "Test Musteri",
                    Department = "Satis",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(customer, "Customer123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customer, "Customer");
                }
            }
        }
    }
}
