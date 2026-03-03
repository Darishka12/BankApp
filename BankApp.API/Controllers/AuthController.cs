using BankApp.DTOs;
using BankApp.Services;
using BankApp.Infrastructure.Data;
using BankApp.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Security.Cryptography;

namespace BankApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BankDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(BankDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            // Проверка, существует ли пользователь
            if (await _context.Users.AnyAsync(u => u.Login == model.Username))
            {
                return BadRequest("Пользователь уже существует");
            }

            // Создаём клиента
            var client = new Client
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            // Создаём пользователя
            var user = new User
            {
                Login = model.Username,
                Password = model.Password,  // ← ИСПРАВЛЕНО: Password вместо PasswordHash
                ClientId = client.ClientId,
                // LastLogin убираем - нет такого свойства в модели
                Role = model.Role ?? "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Пользователь успешно зарегистрирован");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.Login == model.Username && u.Password == model.Password);

            if (user == null)
                return Unauthorized("Неверное имя пользователя или пароль");

            var roles = new List<string> { user.Role ?? "User" };

            // Генерация токенов
            var token = _tokenService.GenerateToken(user.Login, roles);
            var refreshToken = GenerateRefreshToken();

            // Сохраняем refresh token в БД
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.UserId,
                Token = refreshToken,
                Expires = DateTime.UtcNow.AddDays(7),
                Created = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            return Ok(new RefreshTokenResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Username = user.Login,
                Email = user.Client?.Email ?? "",
                Role = user.Role ?? "User"
            });
        }

        // ← НОВЫЙ ЗАЩИЩЁННЫЙ МЕТОД:
        [HttpGet("me")]
        [Authorize]  // ← Только для авторизованных пользователей
        public IActionResult GetUserInfo()
        {
            // Получаем имя пользователя из токена
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Пользователь не найден в токене");
            }

            // Возвращаем информацию о текущем пользователе
            return Ok(new
            {
                Username = username,
                Message = "Это защищённый endpoint. Вы авторизованы!"
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            var refreshToken = request.RefreshToken;

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return BadRequest("Refresh token is required");
            }

            // Находим refresh токен в БД
            var tokenEntity = await _context.RefreshTokens
                .Include(rt => rt.User)
                .ThenInclude(u => u.Client)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (tokenEntity == null || !tokenEntity.IsActive)
            {
                return Unauthorized("Invalid refresh token");
            }

            // Проверяем, не истёк ли
            if (tokenEntity.IsExpired)
            {
                tokenEntity.Revoked = DateTime.UtcNow;
                tokenEntity.ReasonRevoked = "Expired";
                await _context.SaveChangesAsync();
                return Unauthorized("Refresh token has expired");
            }

            // Генерируем новый JWT
            var newJwtToken = _tokenService.GenerateToken(
                tokenEntity.User.Login,
                new List<string> { tokenEntity.User.Role ?? "User" }
            );

            // Генерируем новый refresh token
            var newRefreshToken = GenerateRefreshToken();

            // Отзываем старый refresh token
            tokenEntity.Revoked = DateTime.UtcNow;
            tokenEntity.ReplacedByToken = newRefreshToken;
            tokenEntity.ReasonRevoked = "Replaced by new token";

            // Сохраняем новый refresh token
            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = tokenEntity.UserId,
                Token = newRefreshToken,
                Expires = DateTime.UtcNow.AddDays(7),
                Created = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(newRefreshTokenEntity);
            await _context.SaveChangesAsync();

            return Ok(new RefreshTokenResponseDto
            {
                Token = newJwtToken,
                RefreshToken = newRefreshToken,
                Username = tokenEntity.User.Login,
                Email = tokenEntity.User.Client?.Email,
                Role = tokenEntity.User.Role
            });
        }

        // Вспомогательный метод для генерации refresh токена
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}