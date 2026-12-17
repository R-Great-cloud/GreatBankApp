
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BankAccountsController : ControllerBase
{
    private readonly BankAccountService _bankAccountService;

    public BankAccountsController(BankAccountService bankAccountService)
    {
        _bankAccountService = bankAccountService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BankAccountDto>>> GetAllBankAccounts(
        CancellationToken cancellationToken)
    {
        List<BankAccountDto> accounts =
            await _bankAccountService.GetAllBankAccountsAsync(
                cancellationToken);

        return Ok(accounts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BankAccountDto>> GetBankAccountById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        BankAccountDto? account =
            await _bankAccountService.GetBankAccountByIdAsync(
                id, cancellationToken);

        if (account == null)
            return NotFound("Bank account not found.");

        return Ok(account);
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<ActionResult<List<BankAccountDto>>> GetBankAccountsByCustomerId(
        int customerId,
        CancellationToken cancellationToken)
    {
        if (customerId <= 0)
            return BadRequest("Invalid customer ID.");

        List<BankAccountDto> accounts =
            await _bankAccountService.GetBankAccountsByCustomerIdAsync(
                customerId, cancellationToken);

        return Ok(accounts);
    }

    [HttpPost]
    public async Task<ActionResult<BankAccountDto>> CreateBankAccount(
        [FromBody] CreateBankAccountDto createDto,
        CancellationToken cancellationToken)
    {
        var result = await _bankAccountService.CreateBankAccountAsync(
            createDto, cancellationToken);

        if (result == null)
            return BadRequest(
                "Unable to create bank account. Check customer ID and initial deposit.");

        return CreatedAtAction(
            nameof(GetBankAccountById),
            new { id = result.AccountId },
            result);
    }

    [HttpPost("{id:int}/deposit")]
    public async Task<IActionResult> Deposit(
        int id,
        [FromBody] TransactionRequestDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        if (request.Amount <= 0)
            return BadRequest("Deposit amount must be greater than zero.");

        BankAccountDto? account =
            await _bankAccountService.GetBankAccountByIdAsync(
                id, cancellationToken);

        if (account == null)
            return NotFound("Bank account not found.");

        bool success = await _bankAccountService.DepositAsync(
            id, request.Amount, cancellationToken);

        if (!success)
            return BadRequest(
                "Deposit failed. The account may not be active.");

        return NoContent();
    }

    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(
        int id,
        [FromBody] TransactionRequestDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        if (request.Amount <= 0)
            return BadRequest("Withdrawal amount must be greater than zero.");

        BankAccountDto? account =
            await _bankAccountService.GetBankAccountByIdAsync(
                id, cancellationToken);

        if (account == null)
            return NotFound("Bank account not found.");

        bool success = await _bankAccountService.WithdrawAsync(
            id, request.Amount, cancellationToken);

        if (!success)
            return BadRequest(
                "Withdrawal failed. Check account status and available balance.");

        return NoContent();
    }

    [HttpGet("{id:int}/transactions")]
    public async Task<ActionResult<List<TransactionDto>>> GetTransactions(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        BankAccountDto? account =
            await _bankAccountService.GetBankAccountByIdAsync(
                id, cancellationToken);

        if (account == null)
            return NotFound("Bank account not found.");

        List<TransactionDto> transactions =
            await _bankAccountService.GetTransactionsAsync(
                id, cancellationToken);

        return Ok(transactions);
    }

    [HttpPost("transfer")]
    public async Task<ActionResult<TransferResult>> TransferFunds(
        [FromBody] TransferRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.FromAccountId <= 0 ||
            request.ToAccountId <= 0)
        {
            return BadRequest("Invalid account ID.");
        }

        if (request.FromAccountId == request.ToAccountId)
            return BadRequest("Cannot transfer money to the same account.");

        if (request.Amount <= 0)
            return BadRequest("Transfer amount must be greater than zero.");

        BankAccountDto? sender =
            await _bankAccountService.GetBankAccountByIdAsync(
                request.FromAccountId, cancellationToken);

        if (sender == null)
            return NotFound("Sender account not found.");

        BankAccountDto? recipient =
            await _bankAccountService.GetBankAccountByIdAsync(
                request.ToAccountId, cancellationToken);

        if (recipient == null)
            return NotFound("Recipient account not found.");

        TransferResult result =
            await _bankAccountService.TransferFundsAsync(
                request.FromAccountId,
                request.ToAccountId,
                request.Amount,
                cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPatch("{id:int}/freeze")]
    public async Task<IActionResult> FreezeAccount(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        bool result = await _bankAccountService.FreezeAccountAsync(
            id, cancellationToken);

        if (!result)
            return BadRequest(
                "Account could not be frozen. It may not exist or may already be closed.");

        return Ok("Account frozen successfully.");
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> ActivateAccount(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        bool result = await _bankAccountService.ActivateAccountAsync(
            id, cancellationToken);

        if (!result)
            return BadRequest(
                "Account could not be activated. It may not exist or may be closed.");

        return Ok("Account activated successfully.");
    }

    [HttpPatch("{id:int}/close")]
    public async Task<IActionResult> CloseAccount(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Invalid account ID.");

        bool result = await _bankAccountService.CloseAccountAsync(
            id, cancellationToken);

        if (!result)
            return BadRequest(
                "Account could not be closed. It may not exist, may already be closed, or may have a non-zero balance.");

        return Ok("Account closed successfully.");
    }
}
