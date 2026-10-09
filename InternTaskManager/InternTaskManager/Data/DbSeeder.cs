using Microsoft.AspNetCore.Identity;


namespace InternTaskManager.Data
{
    public class DbSeeder
    {
        public const string AdminRole = "Admin";
        public const string UserRole = "user";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var config = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            // Im creating the roles provided they do not exist yet

            foreach (var role in new[] { AdminRole, UserRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            // reading the admin details from configurations

            var email = config["SeedAdmin:Email"];
            var password = config["password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("SeedAdmin:Email or SeedAdmin:password is not set. No admin account was created");
                return;
            }
            //creation of the admin user if it does not exist

            var admin = await UserManager.FindByNameAsync(email);
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await UserManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        logger.LogError("Could not create admin: {Error}", error.Description);

                    }
                    return;
                }
            }
            if (!await UserManager.IsInRoleAsync(admin, AdminRole))
            {
                await UserManager.AddToRoleAsync(admin, AdminRole);
            }
        }
    }
}

