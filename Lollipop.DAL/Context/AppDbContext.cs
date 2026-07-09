using Lollipop.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<Interest> Interests => Set<Interest>();
        public DbSet<SiteRole> SiteRoles => Set<SiteRole>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .Property(a => a.Id)
                .UseIdentityColumn();
            modelBuilder.Entity<UserProfile>()
                .Property(u => u.Id)
                .UseIdentityColumn();
            modelBuilder.Entity<Interest>()
                .Property(i => i.Id)
                .UseIdentityColumn();
            modelBuilder.Entity<SiteRole>()
                .Property(i => i.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<Account>()
                .HasOne(a => a.SiteRole)
                .WithMany()
                .HasForeignKey(a => a.SiteRoleId);
            modelBuilder.Entity<UserProfile>()
                .HasOne(profile => profile.Account)
                .WithOne(account => account.UserProfile)
                .HasForeignKey<UserProfile>(profile => profile.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserProfile>()
                .HasMany(profile => profile.Interests)
                .WithMany(interest => interest.UserProfile);
                
        }
    }
}