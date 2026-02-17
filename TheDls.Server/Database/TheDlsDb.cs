using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TheDls.Server.Models;

namespace TheDls.Server.Database
{
    public class TheDlsDb : IdentityDbContext<ApplicationUser>
    {
        public TheDlsDb(DbContextOptions<TheDlsDb> options) : base(options)
        {
        }

        public DbSet<WordleScore> Wordles { get; set; }
        public DbSet<ScrandleScore> Scrandles { get; set; }
        public DbSet<AppSettings> AppSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure user relationships
            builder.Entity<WordleScore>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ScrandleScore>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
