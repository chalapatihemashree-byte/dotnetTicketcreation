using Microsoft.EntityFrameworkCore;
using SupportTickets.Api.Models;

namespace SupportTickets.Api.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            await db.Database.MigrateAsync();

            if (!await db.Users.AnyAsync())
            {
                // TEMP seed: PasswordHash is dummy now (login not built yet)
                db.Users.AddRange(
                    new User { Username = "admin1", PasswordHash = "TEMP", Role = UserRole.Admin },
                    new User { Username = "user1", PasswordHash = "TEMP", Role = UserRole.User }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
