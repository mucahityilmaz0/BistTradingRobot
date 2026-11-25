
using BistTradingRobot.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BistTradingRobot.Data.Database;

public class TradingDbContext : DbContext
{
    public TradingDbContext(DbContextOptions<TradingDbContext> options)
        : base(options)
    {
    }

    public DbSet<StockPrice> StockPrices => Set<StockPrice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StockPrice>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Symbol)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.Source)
                .HasMaxLength(100);

            entity.HasIndex(x => new
            {
                x.Symbol,
                x.Date,
                x.IsAdjusted,
                x.Source
            }).IsUnique();

            entity.Property(x => x.Open).HasPrecision(18, 6);
            entity.Property(x => x.High).HasPrecision(18, 6);
            entity.Property(x => x.Low).HasPrecision(18, 6);
            entity.Property(x => x.Close).HasPrecision(18, 6);
            entity.Property(x => x.Volume).HasPrecision(24, 4);
        });
    }
}
