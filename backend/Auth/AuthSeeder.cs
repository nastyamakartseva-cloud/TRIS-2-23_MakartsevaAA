using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public static class AuthSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<PasswordHasher<AppUser>>();

        var users = new[]
        {
            new AppUser
            {
                Id = 1,
                Name = "Анна Смирнова",
                Login = "manager",
                Role = "Manager"
            },
            new AppUser
            {
                Id = 2,
                Name = "Иван Петров",
                Login = "printer",
                Role = "Printer"
            },
            new AppUser
            {
                Id = 3,
                Name = "Ольга Соколова",
                Login = "production",
                Role = "ProductionManager"
            }
        };

        var passwords = new[]
        {
            "Manager123!",
            "Printer123!",
            "Production123!"
        };

        for (int i = 0; i < users.Length; i++)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(x => x.Login == users[i].Login);

            if (user == null)
            {
                user = users[i];
                user.PasswordHash = hasher.HashPassword(
                    user, passwords[i]);

                context.Users.Add(user);
            }
            else if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = hasher.HashPassword(
                    user, passwords[i]);
            }
        }

        await context.SaveChangesAsync();
    }
}