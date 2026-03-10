using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using BankApp.Infrastructure.Data.Entities;
using BankApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly BankDbContext _context;
        private readonly IExchangeRateService _exchangeRateService;

        public TransactionsController(BankDbContext context, IExchangeRateService exchangeRateService)
        {
            _context = context;
            _exchangeRateService = exchangeRateService;
        }

        // GET: api/Transactions
        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var transactions = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            var result = transactions.Select(t => new TransactionDto
            {
                TransactionId = t.TransactionId,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
                Amount = t.Amount,
                TransactionDate = t.TransactionDate,
                TransactionType = t.TransactionType ?? "Unknown",  // ← Исправлено: ?? "Unknown"
                Description = t.Description,
                FromAccountCurrency = t.FromAccount?.Currency,
                ToAccountCurrency = t.ToAccount?.Currency
            });

            return Ok(result);
        }

        // GET: api/Transactions/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
                return NotFound("Транзакция не найдена");

            return Ok(new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                TransactionType = transaction.TransactionType ?? "Unknown",  // ← Исправлено
                Description = transaction.Description,
                FromAccountCurrency = transaction.FromAccount?.Currency,
                ToAccountCurrency = transaction.ToAccount?.Currency
            });
        }

        // POST: api/Transactions/transfer
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferDto dto)
        {
            // Находим счета
            var fromAccount = await _context.Accounts.FindAsync(dto.FromAccountId);
            var toAccount = await _context.Accounts.FindAsync(dto.ToAccountId);

            if (fromAccount == null || toAccount == null)
                return NotFound("Один из счетов не найден");

            // Проверяем, что счета принадлежат одному клиенту
            if (fromAccount.ClientId != toAccount.ClientId)
                return BadRequest("Перевод возможен только между счетами одного клиента");

            // КОНВЕРТАЦИЯ ВАЛЮТ
            decimal amountToDebit = dto.Amount;
            decimal amountToCredit = dto.Amount;

            if (fromAccount.Currency != toAccount.Currency)
            {
                var rate = await _exchangeRateService.GetExchangeRateAsync(
                    fromAccount.Currency ?? "KGS",
                    toAccount.Currency ?? "KGS");

                amountToCredit = dto.Amount * rate;
            }

            // Проверяем баланс
            if (fromAccount.Balance < amountToDebit)
                return BadRequest("Недостаточно средств на счёте");

            // Создаём транзакцию
            var transaction = new Transaction
            {
                FromAccountId = fromAccount.AccountId,
                ToAccountId = toAccount.AccountId,
                Amount = dto.Amount,
                TransactionDate = DateTime.UtcNow,
                TransactionType = "Transfer",  // ← Всегда задаём значение
                Description = dto.Description ??
                    ((fromAccount.Currency ?? "KGS") != (toAccount.Currency ?? "KGS")
                        ? $"Конвертация: {dto.Amount} {fromAccount.Currency} → {amountToCredit:F2} {toAccount.Currency}"
                        : "Перевод между счетами")
            };

            // Обновляем балансы
            fromAccount.Balance -= amountToDebit;
            toAccount.Balance += amountToCredit;

            // Сохраняем изменения
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Перевод успешно выполнен",
                transactionId = transaction.TransactionId,
                debitedAmount = amountToDebit,
                debitedCurrency = fromAccount.Currency,
                creditedAmount = amountToCredit,
                creditedCurrency = toAccount.Currency,
                fromBalance = fromAccount.Balance,
                toBalance = toAccount.Balance
            });
        }

        // POST: api/Transactions/deposit
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositTransactionDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null)
                return NotFound("Счёт не найден");

            // Создаём транзакцию пополнения
            var transaction = new Transaction
            {
                FromAccountId = 0,  // ← 0 вместо null (если свойство int, а не int?)
                ToAccountId = account.AccountId,
                Amount = dto.Amount,
                TransactionDate = DateTime.UtcNow,
                TransactionType = "Deposit",  // ← Всегда задаём значение
                Description = dto.Description ?? "Пополнение счёта"
            };

            // Обновляем баланс
            account.Balance += dto.Amount;

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Счёт успешно пополнен",
                transactionId = transaction.TransactionId,
                newBalance = account.Balance
            });
        }

        // POST: api/Transactions/withdraw
        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawTransactionDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null)
                return NotFound("Счёт не найден");

            // Проверяем баланс
            if (account.Balance < dto.Amount)
                return BadRequest("Недостаточно средств на счёте");

            // Создаём транзакцию снятия
            var transaction = new Transaction
            {
                FromAccountId = account.AccountId,
                ToAccountId = 0,  // ← 0 вместо null (если свойство int, а не int?)
                Amount = dto.Amount,
                TransactionDate = DateTime.UtcNow,
                TransactionType = "Withdrawal",  // ← Всегда задаём значение
                Description = dto.Description ?? "Снятие со счёта"
            };

            // Обновляем баланс
            account.Balance -= dto.Amount;

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Средства успешно сняты",
                transactionId = transaction.TransactionId,
                newBalance = account.Balance
            });
        }
    }
}