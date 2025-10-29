using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountStatementApp.Models
{
    public class BalanceHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BalanceId { get; set; }

        [ForeignKey("BalanceId")]
        public Balance Balance { get; set; }

        public DateTime TransactionDate { get; set; }
        public decimal Prev_Balance { get; set; }
        public decimal Debtor { get; set; } // Debit Amount
        public decimal Creditor { get; set; } // Credit Amount
        public string Description { get; set; } // Transaction description
    }
}
