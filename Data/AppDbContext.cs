using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _3King.fridge.Models;

namespace _3King.fridge.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<FridgeListing> FridgeListings { get; set; }
    public DbSet<BidRecord>     BidRecords     { get; set; }

    // Finance
    public DbSet<Transaction>   Transactions   { get; set; }
    public DbSet<SaleOrder>     SaleOrders     { get; set; }
    public DbSet<SaleOrderItem> SaleOrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);  // ← จำเป็นสำหรับ Identity entities
        modelBuilder.Entity<FridgeListing>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Bids)
             .WithOne(b => b.Listing)
             .HasForeignKey(b => b.ListingId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BidRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ListingId, x.PlacedAt });
        });

        modelBuilder.Entity<SaleOrder>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Items)
             .WithOne(i => i.SaleOrder)
             .HasForeignKey(i => i.SaleOrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SaleOrderItem>(e => e.HasKey(x => x.Id));
        modelBuilder.Entity<Transaction>(e => e.HasKey(x => x.Id));
    }
}
