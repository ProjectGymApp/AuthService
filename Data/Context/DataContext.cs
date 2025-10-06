using AuthServices.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthServices.Data.Context
{
    public class DataContext(DbContextOptions options) : IdentityDbContext<UsersEntity>(options)
    {

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<UsersEntity>().ToTable("Gym_Auth_AspNetUsers");
            builder.Entity<IdentityRole>().ToTable("Gym_Auth_AspNetRoles");
            builder.Entity<IdentityUserRole<string>>().ToTable("Gym_Auth_AspNetUserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("Gym_Auth_AspNetUserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("Gym_Auth_AspNetUserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("Gym_Auth_AspNetRoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("Gym_Auth_AspNetUserTokens");

            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }
    }
}
