using Microsoft.EntityFrameworkCore;
using UserWallet.Entities;

namespace UserWallet.DBContext;

public class UserWalletDbContext(DbContextOptions<UserWalletDbContext> options) : DbContext(options)
{
    public DbSet<Wallet> UserWallets { get; set; }
    public DbSet<WalletTransaction> WalletTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>()
           .HasKey(x => x.WalletId);

        modelBuilder.Entity<Wallet>()
            .Property(x => x.WalletId)
            .ValueGeneratedOnAdd(); // Auto-increment

        modelBuilder.Entity<WalletTransaction>()
            .HasKey(x => x.TransactionId);

        modelBuilder.Entity<WalletTransaction>()
            .Property(x => x.TransactionId)
            .ValueGeneratedOnAdd(); // Auto-increment

        modelBuilder.Entity<Wallet>()
            .HasIndex(x => x.UserId)
            .IsUnique();

        modelBuilder.Entity<Wallet>()
            .Property(x => x.Balance)
            .HasPrecision(18, 2);
    }
}
