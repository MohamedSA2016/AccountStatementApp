using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AccountStatementApp.Data;
using AccountStatementApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AccountStatementApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Balance> Accounts { get; set; }
        [BindProperty]
        public int SelectedAccountId { get; set; }

        [BindProperty]
        public DateTime FromDate { get; set; } = new DateTime(DateTime.Now.Year, 1, 1);

        [BindProperty]
        public DateTime ToDate { get; set; } = DateTime.Now;

        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal FinalBalance { get; set; }
        public decimal FirstPrevBalance { get; set; }

        public IList<BalanceHistory> Transactions { get; set; }

        public async Task OnGetAsync()
        {
            Accounts = _context.Balances.AsQueryable();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Accounts = _context.Balances.AsQueryable();

            Transactions = await _context.BalanceHistories
                .Where(bh => bh.BalanceId == SelectedAccountId
                        && bh.TransactionDate >= FromDate
                        && bh.TransactionDate <= ToDate)
                .OrderBy(bh => bh.TransactionDate)
                .ToListAsync();

            var account = await _context.Balances.FindAsync(SelectedAccountId);
            if (Transactions.Any())
            {
                FirstPrevBalance = Transactions.First().Prev_Balance;
                TotalDebit = Transactions.Sum(t => t.Debtor);
                TotalCredit = Transactions.Sum(t => t.Creditor);

                FinalBalance = account.AccountType == "Debit"
                    ? (FirstPrevBalance + TotalDebit - TotalCredit)
                    : (FirstPrevBalance + TotalCredit - TotalDebit);
            }

            return Page();
        }
    }
}
