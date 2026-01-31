using Microsoft.AspNetCore.Mvc;
using UserWallet.DTO;
using UserWallet.Services;

namespace UserWallet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserWalletController(IUserWalletService walletService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateWallet(long userId)
    {
        var wallet = await walletService.CreateWalletAsync(userId);
        return Ok(wallet);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetWallet(long userId)
    {
        var wallet = await walletService.GetWalletAsync(userId);
        if (wallet == null)
            return NotFound();

        return Ok(wallet);
    }

    [HttpPost("{userId}/credit")]
    public async Task<IActionResult> Credit(long userId, CreditDto dto)
    {
        await walletService.CreditAsync(userId, dto);
        return Ok($"Rs. {dto.Amount} is credited successful");
    }

    [HttpPost("{userId}/debit")]
    public async Task<IActionResult> Debit(long userId, DebitDto dto)
    {
        await walletService.DebitAsync(userId, dto);
        return Ok($"Rs. {dto.Amount} is debited successful");
    }
}
