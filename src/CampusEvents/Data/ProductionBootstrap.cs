using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
namespace CampusEvents.Data;
public static class ProductionBootstrap
{
    public static async Task RunAsync(IServiceProvider services, IConfiguration config)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var email = config["Bootstrap:Email"];
        var password = config["Bootstrap:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Supply private bootstrap email and password.");
        if (await users.FindByEmailAsync(email) is not null || await users.FindByNameAsync(email) is not null) throw new InvalidOperationException("Bootstrap refuses existing accounts; use an authorized operator procedure.");
        if (await roles.RoleExistsAsync(RoleNames.Administrator) && (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count > 0) throw new InvalidOperationException("An Administrator already exists.");
        foreach (var name in new[] { RoleNames.Administrator, RoleNames.Organizer })
            if (!await roles.RoleExistsAsync(name) && !(await roles.CreateAsync(new IdentityRole(name))).Succeeded) throw new InvalidOperationException("Role bootstrap failed.");
        var user = new ApplicationUser { UserName = email, Email = email, DisplayName = "Campus Administrator" };
        if (!(await users.CreateAsync(user, password)).Succeeded) throw new InvalidOperationException("Administrator account creation failed.");
        if (!(await users.AddToRoleAsync(user, RoleNames.Administrator)).Succeeded) { await users.DeleteAsync(user); throw new InvalidOperationException("Administrator role assignment failed."); }
        Console.WriteLine("Administrator bootstrap completed. Remove all temporary bootstrap settings.");
    }
}
