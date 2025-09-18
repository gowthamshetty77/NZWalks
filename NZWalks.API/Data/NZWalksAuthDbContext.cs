using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalks.API.Data
{
    /*
     IdentityDbContext is a built-in DbContext class provided by ASP.NET Core Identity that is 
    responsible for managing authentication and authorization data in your database.
     */
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options) { }


        //public NZWalksAuthDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var readerRoleId = "1d594970-58eb-47fd-b3d0-20752a4a0afc";
            var writerRoleId = "15d5d2a3-4d1c-45a4-9781-317dc17e3177";

            /*
             IdentityRole is a built-in class provided by ASP.NET Core Identity to represent roles in your application.
             A role defines a group of permissions or access level for users.
             */

            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = readerRoleId,
                    ConcurrencyStamp = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper()
                },
                new IdentityRole
                {
                    Id = writerRoleId,
                    ConcurrencyStamp = writerRoleId,
                    Name = "Writer",
                    NormalizedName = "Writer".ToUpper()
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }



    }
}
