using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserWallet.Entities;

public class Wallet
{
    [Key]
    [Column("walletId")]
    public long WalletId { get; set; }
    public long UserId { get; set; }

    public decimal Balance { get; private set; }

    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }

    public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();

    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        Balance += amount;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (Balance < amount)
            throw new InvalidOperationException("Insufficient balance.");

        Balance -= amount;
        UpdatedOn = DateTime.UtcNow;
    }
}

public class WalletTransaction
{
    public long TransactionId { get; set; }
    public long WalletId { get; set; }

    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = null!; // CREDIT / DEBIT
    public string Reference { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public Wallet Wallet { get; set; } = null!;
}

