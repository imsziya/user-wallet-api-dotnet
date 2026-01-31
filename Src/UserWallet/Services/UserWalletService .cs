using Microsoft.EntityFrameworkCore;
using UserWallet.DBContext;
using UserWallet.DTO;
using UserWallet.Entities;

namespace UserWallet.Services;

public interface IUserWalletService
{
    Task<Wallet> CreateWalletAsync(long userId);
    Task<WalletDto?> GetWalletAsync(long userId);
    Task CreditAsync(long userId, CreditDto dto);
    Task DebitAsync(long userId, DebitDto dto);
}
public class UserWalletService(UserWalletDbContext _context) : IUserWalletService
{
    public async Task<Wallet> CreateWalletAsync(long userId)
    {
        var wallet = new Wallet
        {
            UserId = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedOn = DateTime.UtcNow
        };

        _context.UserWallets.Add(wallet);
        await _context.SaveChangesAsync();

        return wallet;
    }

    public async Task CreditAsync(long userId, CreditDto dto)
    {
        //using var transaction = await _context.Database.BeginTransactionAsync();

        var wallet = await _context.UserWallets
            .FirstOrDefaultAsync(x => x.UserId == userId) ?? throw new KeyNotFoundException("Wallet not found.");
        wallet.Credit(dto.Amount);

        _context.WalletTransactions.Add(new WalletTransaction
        {
            WalletId = wallet.WalletId,
            Amount = dto.Amount,
            TransactionType = "CREDIT",
            Reference = dto.Reference,
            CreatedOn = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        //await transaction.CommitAsync();
    }

    public async Task DebitAsync(long userId, DebitDto dto)
    {
        var supportsTransactions = !_context.Database.IsInMemory();

        using var transaction = supportsTransactions
            ? await _context.Database.BeginTransactionAsync()
            : null;

        var wallet = await _context.UserWallets
            .FirstOrDefaultAsync(x => x.UserId == userId) ?? throw new KeyNotFoundException("Wallet not found.");

        // Business rule
        wallet.Debit(dto.Amount);

        _context.WalletTransactions.Add(new WalletTransaction
        {
            WalletId = wallet.WalletId,
            Amount = dto.Amount,
            TransactionType = "DEBIT",
            Reference = dto.Reference,
            CreatedOn = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        if (transaction != null)
            await transaction.CommitAsync();
    }

    public async Task<WalletDto?> GetWalletAsync(long userId)
    {
        var wallet =  await _context.UserWallets
            .Include(x => x.Transactions)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        var response = new WalletDto
        {
            WalletId = wallet!.WalletId,
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            Transactions = [.. wallet.Transactions.Select(t => new WalletTransactionDto
            {
                TransactionId = t.TransactionId,
                Amount = t.Amount,
                TransactionType = t.TransactionType,
                CreatedOn = t.CreatedOn
            })]
        };

        return response;
    }
}
