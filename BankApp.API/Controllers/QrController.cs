using BankApp.DTOs;
using BankApp.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using System.Text;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QrController : ControllerBase
    {
        private readonly BankDbContext _context;

        public QrController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Qr/generate/{accountId}
        [HttpGet("generate/{accountId}")]
        public async Task<IActionResult> GenerateQr(int accountId, decimal? amount = null)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null)
                return NotFound("Счёт не найден");

            // Формируем данные для QR
            var qrData = new
            {
                accountNumber = account.AccountNumber,
                accountId = account.AccountId,
                amount = amount,
                timestamp = DateTime.UtcNow.ToString("o")
            };

            var jsonString = System.Text.Json.JsonSerializer.Serialize(qrData);

            // Генерируем QR код
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(jsonString, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeImage = qrCode.GetGraphic(20);

            // Возвращаем как PNG
            return File(qrCodeImage, "image/png", $"qr-{accountId}.png");
        }

        // POST: api/Qr/pay
        [HttpPost("pay")]
        public async Task<IActionResult> PayByQr([FromBody] QrPaymentDto dto)
        {
            // Парсим QR данные
            var qrData = System.Text.Json.JsonSerializer.Deserialize<QrData>(dto.QrData);
            if (qrData == null)
                return BadRequest("Неверный формат QR кода");

            // Находим счёт получателя
            var toAccount = await _context.Accounts.FindAsync(qrData.accountId);
            if (toAccount == null)
                return NotFound("Счёт получателя не найден");

            // Находим счёт отправителя (первый счёт пользователя)
            // В реальном проекте нужно брать из токена
            var fromAccount = await _context.Accounts.FirstOrDefaultAsync();
            if (fromAccount == null)
                return NotFound("Счёт отправителя не найден");

            // Проверяем баланс
            if (fromAccount.Balance < dto.Amount)
                return BadRequest("Недостаточно средств");

            // Выполняем перевод
            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            // Создаём транзакцию
            var transaction = new Infrastructure.Data.Entities.Transaction
            {
                FromAccountId = fromAccount.AccountId,
                ToAccountId = toAccount.AccountId,
                Amount = dto.Amount,
                TransactionDate = DateTime.UtcNow,
                TransactionType = "QR Payment",
                Description = dto.Description ?? "Оплата по QR"
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Оплата по QR успешна",
                transactionId = transaction.TransactionId,
                amount = dto.Amount
            });
        }

        // Класс для парсинга QR данных
        private class QrData
        {
            public string accountNumber { get; set; }
            public int accountId { get; set; }
            public decimal? amount { get; set; }
        }
    }
}