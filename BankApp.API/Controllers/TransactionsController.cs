using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using BankApp.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public TransactionsController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Transactions
        // Получить все транзакции текущего пользователя
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
                return NotFound("Пользователь не найден");

            // Получаем все счета пользователя
            var userAccountIds = await _context.Accounts
                .Where(a => a.ClientId == user.ClientId)
                .Select(a => a.AccountId)
                .ToListAsync();

            // Получаем транзакции где пользователь отправитель или получатель
            var transactions = await _context.Transactions
                .Where(t => userAccountIds.Contains(t.FromAccountId.Value) ||
                           userAccountIds.Contains(t.ToAccountId.Value))
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new TransactionDto
                {
                    TransactionId = t.TransactionId,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    TransactionType = t.TransactionType,
                    Description = t.Description
                })
                .ToListAsync();

            return Ok(transactions);
        }

        // POST: api/Transactions/transfer
        // Перевод денег между счетами
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferDto model)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
                return NotFound("Пользователь не найден");

            // Находим счёт отправителя (первый счёт пользователя)
            var fromAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.ClientId == user.ClientId);

            if (fromAccount == null)
                return BadRequest("У вас нет счёта");

            // Находим счёт получателя
            var toAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == model.ToAccountId);

            if (toAccount == null)
                return NotFound("Счёт получателя не найден");

            // Проверка баланса
            if (fromAccount.Balance < model.Amount)
                return BadRequest("Недостаточно средств");

            // Проверка на отрицательную сумму
            if (model.Amount <= 0)
                return BadRequest("Сумма должна быть больше нуля");

            // Выполняем перевод
            fromAccount.Balance -= model.Amount;
            toAccount.Balance += model.Amount;

            // Создаём запись о транзакции
            var transaction = new Transaction
            {
                FromAccountId = fromAccount.AccountId,
                ToAccountId = toAccount.AccountId,
                Amount = model.Amount,
                TransactionDate = DateTime.UtcNow,
                TransactionType = "Transfer",
                Description = model.Description ?? "Перевод средств"
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Перевод успешно выполнен",
                transactionId = transaction.TransactionId,
                fromBalance = fromAccount.Balance,
                toBalance = toAccount.Balance
            });
        }

        // GET: api/Transactions/{id}
        // Получить конкретную транзакцию
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDto>> GetTransaction(int id)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
                return NotFound("Пользователь не найден");

            var userAccountIds = await _context.Accounts
                .Where(a => a.ClientId == user.ClientId)
                .Select(a => a.AccountId)
                .ToListAsync();

            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == id &&
                                         (userAccountIds.Contains(t.FromAccountId.Value) ||
                                          userAccountIds.Contains(t.ToAccountId.Value)));

            if (transaction == null)
                return NotFound("Транзакция не найдена");

            return Ok(new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                TransactionType = transaction.TransactionType,
                Description = transaction.Description
            });
        }

        // GET: api/Transactions/account/{accountId}
        // Получить транзакции конкретного счёта
        [HttpGet("account/{accountId}")]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAccountTransactions(int accountId)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
                return NotFound("Пользователь не найден");

            // Проверяем, что счёт принадлежит пользователю
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId && a.ClientId == user.ClientId);

            if (account == null)
                return NotFound("Счёт не найден или не принадлежит вам");

            var transactions = await _context.Transactions
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new TransactionDto
                {
                    TransactionId = t.TransactionId,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    TransactionType = t.TransactionType,
                    Description = t.Description
                })
                .ToListAsync();

            return Ok(transactions);
        }
    }
}