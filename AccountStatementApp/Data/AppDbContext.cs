using Microsoft.EntityFrameworkCore;
using AccountStatementApp.Models;
using System;

namespace AccountStatementApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Balance> Balances { get; set; }
        public DbSet<BalanceHistory> BalanceHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed mock balances
            modelBuilder.Entity<Balance>().HasData(
                new Balance { BalanceId = 11038, AccountCode = "C001", AccountName = "Clients Class A", AccountType = "Debit" },
                new Balance { BalanceId = 11039, AccountCode = "C002", AccountName = "Clients Class B", AccountType = "Credit" }
            );

            // Seed mock balance history
            modelBuilder.Entity<BalanceHistory>().HasData(
                new BalanceHistory { Id = 1, BalanceId = 11038, TransactionDate = new DateTime(2025, 1, 1), Prev_Balance = 1000, Debtor = 500, Creditor = 200, Description = "Invoice #1001" },
                new BalanceHistory { Id = 2, BalanceId = 11038, TransactionDate = new DateTime(2025, 1, 10), Prev_Balance = 1300, Debtor = 200, Creditor = 100, Description = "Payment #1002" },
                new BalanceHistory { Id = 3, BalanceId = 11039, TransactionDate = new DateTime(2025, 2, 5), Prev_Balance = 2000, Debtor = 0, Creditor = 500, Description = "Invoice #2001" }
            );
        }
    }
}
