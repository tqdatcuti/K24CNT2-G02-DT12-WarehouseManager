// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Models;

namespace WarehouseManager.Data;

public class WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
{
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<ReceiptLine> ReceiptLines => Set<ReceiptLine>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<IssueLine> IssueLines => Set<IssueLine>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<TransferLine> TransferLines => Set<TransferLine>();
    public DbSet<Stocktake> Stocktakes => Set<Stocktake>();
    public DbSet<StocktakeLine> StocktakeLines => Set<StocktakeLine>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Warehouse
        b.Entity<Warehouse>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(20);
            e.Property(x => x.Name).HasMaxLength(150);
        });

        // Category
        b.Entity<Category>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(50);
            e.Property(x => x.Name).HasMaxLength(150);
        });

        // Unit
        b.Entity<Unit>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.Name).HasMaxLength(100);
        });

        // Item
        b.Entity<Item>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasOne(x => x.Category).WithMany(c => c.Items).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Unit).WithMany(u => u.Items).HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MinStock).HasPrecision(18, 3);
        });

        // Partner
        b.Entity<Partner>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(100);
        });

        // Receipt
        b.Entity<Receipt>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.Warehouse).WithMany(w => w.Receipts).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Partner).WithMany(p => p.Receipts).HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.SetNull);
        });

        // ReceiptLine
        b.Entity<ReceiptLine>(e =>
        {
            e.HasOne(x => x.Receipt).WithMany(r => r.Lines).HasForeignKey(x => x.ReceiptId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.ReceiptLines).HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.UnitPrice).HasPrecision(18, 3);
        });

        // Issue
        b.Entity<Issue>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.Warehouse).WithMany(w => w.Issues).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Partner).WithMany(p => p.Issues).HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.SetNull);
        });

        // IssueLine
        b.Entity<IssueLine>(e =>
        {
            e.HasOne(x => x.Issue).WithMany(i => i.Lines).HasForeignKey(x => x.IssueId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.IssueLines).HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
        });

        // Transfer
        b.Entity<Transfer>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.FromWarehouse).WithMany(w => w.TransfersOut).HasForeignKey(x => x.FromWarehouseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ToWarehouse).WithMany(w => w.TransfersIn).HasForeignKey(x => x.ToWarehouseId).OnDelete(DeleteBehavior.Restrict);
        });

        // TransferLine
        b.Entity<TransferLine>(e =>
        {
            e.HasOne(x => x.Transfer).WithMany(t => t.Lines).HasForeignKey(x => x.TransferId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.TransferLines).HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
        });

        // Stocktake
        b.Entity<Stocktake>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.Warehouse).WithMany(w => w.Stocktakes).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        });

        // StocktakeLine
        b.Entity<StocktakeLine>(e =>
        {
            e.HasOne(x => x.Stocktake).WithMany(s => s.Lines).HasForeignKey(x => x.StocktakeId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.StocktakeLines).HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SystemQuantity).HasPrecision(18, 3);
            e.Property(x => x.ActualQuantity).HasPrecision(18, 3);
            e.Ignore(x => x.Difference);
        });

        // Inventory
        b.Entity<Inventory>(e =>
        {
            e.HasIndex(x => new { x.WarehouseId, x.ItemId }).IsUnique();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasOne(x => x.Warehouse).WithMany(w => w.Inventories).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.Inventories).HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.ReservedQuantity).HasPrecision(18, 3);
            e.Ignore(x => x.AvailableQuantity);
        });

        // StockMovement
        b.Entity<StockMovement>(e =>
        {
            e.HasIndex(x => new { x.InventoryId, x.CreatedAt });
            e.HasOne(x => x.Inventory).WithMany(i => i.Movements).HasForeignKey(x => x.InventoryId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.QuantityChange).HasPrecision(18, 3);
            e.Property(x => x.QuantityBefore).HasPrecision(18, 3);
            e.Property(x => x.QuantityAfter).HasPrecision(18, 3);
        });

        // Identity custom table names
        b.Entity<IdentityUser>().ToTable("Users");
        b.Entity<IdentityRole>().ToTable("Roles");
        b.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        b.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        b.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        b.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        b.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
    }
}