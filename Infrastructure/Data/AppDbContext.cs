using AuctionHouse_labb.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse_labb.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Auction> Auctions => Set<Auction>();
        public DbSet<Bid> Bids => Set<Bid>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasMaxLength(20);

            modelBuilder.Entity<Auction>()
                .Property(a => a.StartingPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Bid>()
                .Property(b => b.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Bid>()
               .HasOne(b => b.User)
               .WithMany(u => u.Bids)
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
