using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountStatementApp.Models
{
    public class Balance
    {
        [Key]
        public int BalanceId { get; set; }
        [Required]
        public string AccountCode { get; set; }
        [Required]
        public string AccountName { get; set; }
        [Required]
        public string AccountType { get; set; } // "Debit" or "Credit"

        public virtual ICollection<BalanceHistory> BalanceHistories { get; set; }
    }

   
}
