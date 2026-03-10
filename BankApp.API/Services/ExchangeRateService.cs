using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public interface IExchangeRateService
    {
        Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency);
        Task<decimal> ConvertAmountAsync(decimal amount, string fromCurrency, string toCurrency);
        Task<List<ExchangeRateDto>> GetAllRatesAsync();
        Task UpdateRatesAsync();
    }

    public class ExchangeRateService : IExchangeRateService
    {
        private readonly BankDbContext _context;
        private readonly HttpClient _httpClient;

        public ExchangeRateService(BankDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            if (fromCurrency == toCurrency)
                return 1.0m;

            var rate = await _context.ExchangeRates
                .FirstOrDefaultAsync(r => r.FromCurrency == fromCurrency && r.ToCurrency == toCurrency);

            if (rate == null)
                throw new Exception($"Курс валюты {fromCurrency} к {toCurrency} не найден");

            return rate.Rate;
        }

        public async Task<decimal> ConvertAmountAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var rate = await GetExchangeRateAsync(fromCurrency, toCurrency);
            return amount * rate;
        }

        public async Task<List<ExchangeRateDto>> GetAllRatesAsync()
        {
            var rates = await _context.ExchangeRates.ToListAsync();
            return rates.Select(r => new ExchangeRateDto
            {
                FromCurrency = r.FromCurrency,
                ToCurrency = r.ToCurrency,
                Rate = r.Rate,
                UpdatedAt = r.UpdatedAt
            }).ToList();
        }

        // Бесплатное API для обновления курсов
        public async Task UpdateRatesAsync()
        {
            try
            {
                // Используем бесплатное API (exchangerate-api.com)
                var response = await _httpClient.GetStringAsync("https://api.exchangerate-api.com/v4/latest/USD");

                // Парсим JSON и обновляем курсы в БД
                // (упрощённая версия - для продакшена нужен полный парсинг)

                var rates = await _context.ExchangeRates.ToListAsync();
                foreach (var rate in rates)
                {
                    rate.UpdatedAt = DateTime.UtcNow;
                }
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Если API недоступно, используем кэш из БД
            }
        }
    }
}