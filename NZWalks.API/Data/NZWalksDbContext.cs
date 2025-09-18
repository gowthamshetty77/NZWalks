using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions) { }

        /*
         * public NZWalksDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }
         
         System.InvalidOperationException: 'The DbContextOptions passed to the NZWalksDbContext 
        constructor must be a DbContextOptions<NZWalksDbContext>. When registering multiple DbContext 
        types, make sure that the constructor for each context type has a DbContextOptions<TContext> 
        parameter rather than a non-generic DbContextOptions parameter.'
         */

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, Medium, Hard

            var difficulties = new List<Difficulty>()
            {
                new Difficulty
                {
                    Id = Guid.Parse("b43d117a-86d2-4de6-8541-b842afb6d0c2"),
                    Name = "Easy"
                },
                new Difficulty
                {
                    Id = Guid.Parse("422e6504-ae56-488c-8b26-4f0af6f1475f"),
                    Name = "Medium"
                },
                new Difficulty
                {
                    Id = Guid.Parse("d54b139b-d85b-4067-b3c8-e552e3dcb66c"),
                    Name = "Hard"
                }
            };

            // Seed Difficulties
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // Seed data for Regions
            var regions = new List<Region>()
            {
                new Region
                {
                    Id = Guid.Parse("542b9342-a4db-48b7-8217-9ba1b129145d"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageUrl = "https://example.com/images/auckland.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("f7cf295f-d7d0-4444-a4b3-917ed39eb080"),
                    Name = "Wellington",
                    Code = "WLG",
                    RegionImageUrl = "https://example.com/images/wellington.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("cd3926de-5898-4c12-ad10-ee5363ef16c4"),
                    Name = "Christchurch",
                    Code = "CHC",
                    RegionImageUrl = "https://example.com/images/christchurch.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("c221361c-75b3-45f4-8857-ef47bc3818a5"),
                    Name = "Hamilton",
                    Code = "HML",
                    RegionImageUrl = "https://example.com/images/hamilton.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("7ff25c8b-57ec-41ab-8fe8-ab3cb8901960"),
                    Name = "Tauranga",
                    Code = "TRG",
                    RegionImageUrl = "https://example.com/images/tauranga.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("a6f3d55b-3386-4b1e-b811-9c93d61122be"),
                    Name = "Dunedin",
                    Code = "DUD",
                    RegionImageUrl = "https://example.com/images/dunedin.jpg"
                },
            };

            // Seed Regions
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
