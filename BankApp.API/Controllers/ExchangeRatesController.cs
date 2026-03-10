using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using BankApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;
        private readonly BankDbContext _context;

        public ExchangeRatesController(IExchangeRateService exchangeRateService, BankDbContext context)
        {
            _exchangeRateService = exchangeRateService;
            _context = context;
        }

        // GET: api/ExchangeRates
        [HttpGet]
        public async Task<IActionResult> GetAllRates()
        {
            var rates = await _exchangeRateService.GetAllRatesAsync();
            return Ok(rates);
        }

        // GET: api/ExchangeRates/convert?amount=100&from=USD&to=KGS
        [HttpGet("convert")]
        public async Task<IActionResult> ConvertCurrency(decimal amount, string from, string to)
        {
            var convertedAmount = await _exchangeRateService.ConvertAmountAsync(amount, from, to);
            var rate = await _exchangeRateService.GetExchangeRateAsync(from, to);

            return Ok(new
            {
                fromAmount = amount,
                fromCurrency = from,
                toAmount = convertedAmount,
                toCurrency = to,
                rate = rate,
                updatedAt = DateTime.UtcNow
            });
        }

        // POST: api/ExchangeRates/update
        [HttpPost("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRates()
        {
            await _exchangeRateService.UpdateRatesAsync();
            return Ok(new { message = "Курсы валют обновлены" });
        }
    }
}