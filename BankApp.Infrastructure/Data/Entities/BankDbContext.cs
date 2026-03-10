using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using BankApp.Infrastructure.Data.Entities;

namespace BankApp.Infrastructure.Data
{
    public partial class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Transaction> Transactions { get; set; }
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
        public virtual DbSet<Deposit> Deposits { get; set; }
        public virtual DbSet<ExchangeRate> ExchangeRates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.FirstName).HasMaxLength(50);
                entity.Property(e => e.LastName).HasMaxLength(50);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Login).HasMaxLength(50);
                entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("User");
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.AccountId);
                entity.Property(e => e.AccountNumber).HasMaxLength(50);
                entity.Property(e => e.Balance).HasColumnType("decimal(18, 2)");
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.TransactionType).HasMaxLength(100);
            });

            // ← ДОБАВЛЕНО: Конфигурация RefreshToken
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.RefreshTokenId);
                entity.Property(e => e.Token).HasMaxLength(500);
                entity.Property(e => e.ReplacedByToken).HasMaxLength(500);
                entity.Property(e => e.ReasonRevoked).HasMaxLength(500);
            });

            modelBuilder.Entity<Deposit>(entity =>
            {
                entity.HasKey(e => e.DepositId);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            });

            modelBuilder.Entity<ExchangeRate>(entity =>
            {
                entity.HasKey(e => e.ExchangeRateId);
                entity.Property(e => e.FromCurrency).HasMaxLength(3);
                entity.Property(e => e.ToCurrency).HasMaxLength(3);
                entity.Property(e => e.Rate).HasColumnType("decimal(18, 6)");
            });
        }
    }
}