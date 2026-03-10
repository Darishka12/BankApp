using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using BankApp.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepositsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public DepositsController(BankDbContext context)
        {
            _context = context;
        }

        // POST: api/Deposits/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateDeposit([FromBody] CreateDepositDto dto)
        {
            // Находим счёт
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null)
                return NotFound("Счёт не найден");

            // Проверяем баланс
            if (account.Balance < dto.Amount)
                return BadRequest("Недостаточно средств на счёте");

            // Списываем сумму со счёта
            account.Balance -= dto.Amount;

            // Создаём депозит
            var deposit = new Deposit
            {
                AccountId = dto.AccountId,
                Amount = dto.Amount,
                InterestRate = dto.InterestRate,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(dto.TermMonths),
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            _context.Deposits.Add(deposit);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Депозит успешно открыт",
                depositId = deposit.DepositId,
                endDate = deposit.EndDate
            });
        }

        // GET: api/Deposits
        [HttpGet]
        public async Task<IActionResult> GetDeposits()
        {
            var deposits = await _context.Deposits
                .Include(d => d.Account)
                .ToListAsync();

            var result = deposits.Select(d => new DepositDto
            {
                DepositId = d.DepositId,
                AccountId = d.AccountId,
                Amount = d.Amount,
                InterestRate = d.InterestRate,
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                Status = d.Status,
                EarnedInterest = CalculateInterest(d)
            });

            return Ok(result);
        }

        // GET: api/Deposits/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeposit(int id)
        {
            var deposit = await _context.Deposits
                .Include(d => d.Account)
                .FirstOrDefaultAsync(d => d.DepositId == id);

            if (deposit == null)
                return NotFound("Депозит не найден");

            return Ok(new DepositDto
            {
                DepositId = deposit.DepositId,
                AccountId = deposit.AccountId,
                Amount = deposit.Amount,
                InterestRate = deposit.InterestRate,
                StartDate = deposit.StartDate,
                EndDate = deposit.EndDate,
                Status = deposit.Status,
                EarnedInterest = CalculateInterest(deposit)
            });
        }

        // POST: api/Deposits/close
        [HttpPost("close")]
        public async Task<IActionResult> CloseDeposit([FromBody] CloseDepositDto dto)
        {
            var deposit = await _context.Deposits.FindAsync(dto.DepositId);
            if (deposit == null)
                return NotFound("Депозит не найден");

            if (deposit.Status != "Active")
                return BadRequest("Депозит уже закрыт");

            // Закрываем депозит
            deposit.Status = "Closed";

            // Возвращаем сумму с процентами на счёт
            var totalAmount = deposit.Amount + CalculateInterest(deposit);
            var account = await _context.Accounts.FindAsync(deposit.AccountId);
            if (account != null)
            {
                account.Balance += totalAmount;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Депозит закрыт",
                totalAmount = totalAmount,
                interest = CalculateInterest(deposit)
            });
        }

        // Метод расчёта процентов
        private decimal CalculateInterest(Deposit deposit)
        {
            var days = (DateTime.UtcNow - deposit.StartDate).Days;
            var yearlyInterest = deposit.Amount * (deposit.InterestRate / 100);
            var earnedInterest = yearlyInterest * (days / 365m);
            return Math.Round(earnedInterest, 2);
        }
    }
}