using Microsoft.AspNetCore.Identity;

public static class RoleInitializer
{
    public static async Task InitializeAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "Manager" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@example.com";
        var adminPassword = "Admin@123";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail };
            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        var managerEmail = "manager1@example.com";
        var managerPassword = "Manager@123";
        if (await userManager.FindByEmailAsync(managerEmail) == null)
        {
            var managerUser = new IdentityUser { UserName = managerEmail, Email = managerEmail };
            var result = await userManager.CreateAsync(managerUser, managerPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(managerUser, "Manager");
        }
    }
}
