using LibraryManagementApi.Domain;
using Microsoft.AspNetCore.Identity;
using LibraryManagementApi.Auth;

namespace LibraryManagementApi.Data
{
    public static class SeedData
    {
        public static async Task EnsureSeedData(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Roles
            if (!await roleMgr.RoleExistsAsync(RoleNames.Librarian))
                await roleMgr.CreateAsync(new IdentityRole(RoleNames.Librarian));
            if (!await roleMgr.RoleExistsAsync(RoleNames.Member))
                await roleMgr.CreateAsync(new IdentityRole(RoleNames.Member));

            // Seed catalog if empty
            if (!ctx.Books.Any())
            {
                var a1 = new Author { FirstName = "George", LastName = "Orwell" };
                var a2 = new Author { FirstName = "Harper", LastName = "Lee" };
                var b1 = new Book { Title = "1984", Isbn = "9780451524935", PublishedOn = new DateTime(1949,6,8), TotalCopies = 5, AvailableCopies = 5, Authors = new List<Author> { a1 } };
                var b2 = new Book { Title = "To Kill a Mockingbird", Isbn = "9780061120084", PublishedOn = new DateTime(1960,7,11), TotalCopies = 3, AvailableCopies = 3, Authors = new List<Author> { a2 } };
                var m1 = new Member { FirstName = "Alice", LastName = "Singh", Email = "alice@example.com", Phone = "+91-99999-11111", MembershipNo = "M-0001", JoinedOn = DateTime.UtcNow };
                var m2 = new Member { FirstName = "Ravi", LastName = "Kumar", Email = "ravi@example.com", Phone = "+91-99999-22222", MembershipNo = "M-0002", JoinedOn = DateTime.UtcNow };
                await ctx.AddRangeAsync(a1, a2, b1, b2, m1, m2);
                await ctx.SaveChangesAsync();
            }

            // Users
            async Task<ApplicationUser> EnsureUser(string email, string role)
            {
                var u = await userMgr.FindByEmailAsync(email);
                if (u == null)
                {
                    u = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                    await userMgr.CreateAsync(u, "P@ssw0rd!");
                }
                if (!await userMgr.IsInRoleAsync(u, role))
                    await userMgr.AddToRoleAsync(u, role);
                return u;
            }

            await EnsureUser("librarian@demo.local", RoleNames.Librarian);
            await EnsureUser("member@demo.local", RoleNames.Member);
        }
    }
}
