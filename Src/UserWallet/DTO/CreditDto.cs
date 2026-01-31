namespace UserWallet.DTO;

public class DebitDto
{
    public decimal Amount { get; set; }
    public string Reference { get; set; } = "Debit";
}
public class CreditDto
{
    public decimal Amount { get; set; }
    public string Reference { get; set; } = "Deposit";
}
public class WalletDto
{
    public long WalletId { get; set; }
    public long UserId { get; set; }
    public decimal Balance { get; set; }
    public List<WalletTransactionDto> Transactions { get; set; } = [];
}

public class WalletTransactionDto
{
    public long TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = null!;
    public DateTime CreatedOn { get; set; }
}