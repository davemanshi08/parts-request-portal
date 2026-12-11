using Microsoft.EntityFrameworkCore;
using PartsRequest.Api.Domain;

namespace PartsRequest.Api.Data;

public class PartsDbContext(DbContextOptions<PartsDbContext> options) : DbContext(options)
{
    public DbSet<PartsRequestEntity> PartsRequests => Set<PartsRequestEntity>();
    public DbSet<InventoryItem> Inventory => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<PartsRequestEntity>(e =>
        {
            e.ToTable("PartsRequests");
            e.Property(x => x.PartNumber).HasMaxLength(40).IsRequired();
            e.Property(x => x.Description).HasMaxLength(200).IsRequired();
            e.Property(x => x.Vin).HasMaxLength(17).IsFixedLength().IsRequired();
            e.Property(x => x.RequestedBy).HasMaxLength(80).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.RowVersion).IsRowVersion();
            // Status-filtered list is the hot query on the approvals screen.
            e.HasIndex(x => new { x.Status, x.UpdatedAtUtc });
        });

        b.Entity<InventoryItem>(e =>
        {
            e.ToTable("Inventory");
            e.HasKey(x => x.PartNumber);
            e.Property(x => x.PartNumber).HasMaxLength(40);
            e.HasData(
                new InventoryItem { PartNumber = "BP-100", OnHand = 24 },
                new InventoryItem { PartNumber = "OF-220", OnHand = 0 },
                new InventoryItem { PartNumber = "WB-310", OnHand = 6 });
        });
    }
}

public class InventoryItem
{
    public required string PartNumber { get; set; }
    public int OnHand { get; set; }
}
