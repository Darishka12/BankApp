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
    [Authorize]  // ← Все методы в контроллере защищены
    public class AccountsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public AccountsController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Accounts
        // Получить все счета текущего пользователя
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountDto>>> GetAccounts()
        {
            // Получаем имя текущего пользователя из токена
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized();
            }

            // Находим пользователя в БД
            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
            {
                return NotFound("Пользователь не найден");
            }

            // Получаем все счета клиента
            var accounts = await _context.Accounts
                .Where(a => a.ClientId == user.ClientId)
                .Select(a => new AccountDto
                {
                    AccountId = a.AccountId,
                    ClientId = a.ClientId,
                    AccountNumber = a.AccountNumber,
                    Balance = a.Balance,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(accounts);
        }

        // GET: api/Accounts/5
        // Получить конкретный счёт
        [HttpGet("{id}")]
        public async Task<ActionResult<AccountDto>> GetAccount(int id)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
            {
                return NotFound("Пользователь не найден");
            }

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == id && a.ClientId == user.ClientId);

            if (account == null)
            {
                return NotFound("Счёт не найден");
            }

            return Ok(new AccountDto
            {
                AccountId = account.AccountId,
                ClientId = account.ClientId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt
            });
        }

        // POST: api/Accounts
        // Создать новый счёт
        [HttpPost]
        public async Task<ActionResult<AccountDto>> CreateAccount(CreateAccountDto dto)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == username);

            if (user == null || user.ClientId == null)
            {
                return NotFound("Пользователь не найден");
            }

            // Генерируем номер счёта если не указан
            var accountNumber = dto.AccountNumber ?? GenerateAccountNumber();

            var account = new Account
            {
                ClientId = user.ClientId.Value,
                AccountNumber = accountNumber,
                Balance = 0,
                CreatedAt = DateTime.UtcNow
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAccount), new { id = account.AccountId }, new AccountDto
            {
                AccountId = account.AccountId,
                ClientId = account.ClientId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt
            });
        }

        // Вспомогательный метод для генерации номера счёта
        private string GenerateAccountNumber()
        {
            var random = new Random();
            return random.Next(100000000, 999999999).ToString();
        }
    }
}