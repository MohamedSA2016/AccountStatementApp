using System;
using System.Linq;
using AccountStatementApp.Data;
using AccountStatementApp.Models;

namespace AccountStatementApp.Mock
{
    public class DbSeeder
    {
        internal static void Seed(AppDbContext context)
        {
            // Check if data already exists
            if (context.Balances.Any() || context.BalanceHistories.Any())
                return;

            // Seed balances
            var balances = new[]
            {
                new Balance
                {
                    BalanceId = 11038,
                    AccountCode = "C001",
                    AccountName = "Clients Class A",
                    AccountType = "Debit"
                },
                new Balance
                {
                    BalanceId = 11039,
                    AccountCode = "C002",
                    AccountName = "Clients Class B",
                    AccountType = "Credit"
                }
            };
            context.Balances.AddRange(balances);

            // Seed balance histories
            var histories = new[]
            {
                new BalanceHistory
                {
                    Id = 1,
                    BalanceId = 11038,
                    TransactionDate = new DateTime(2025, 1, 1),
                    Prev_Balance = 1000m,
                    Debtor = 500m,
                    Creditor = 200m,
                    Description = "Invoice #1001"
                },
                new BalanceHistory
                {
                    Id = 2,
                    BalanceId = 11038,
                    TransactionDate = new DateTime(2025, 1, 10),
                    Prev_Balance = 1300m,
                    Debtor = 200m,
                    Creditor = 100m,
                    Description = "Payment #1002"
                },
                new BalanceHistory
                {
                    Id = 3,
                    BalanceId = 11039,
                    TransactionDate = new DateTime(2025, 2, 5),
                    Prev_Balance = 2000m,
                    Debtor = 0m,
                    Creditor = 500m,
                    Description = "Invoice #2001"
                }
            };
            context.BalanceHistories.AddRange(histories);

            // Save changes
            context.SaveChanges();
        }
    }
}
