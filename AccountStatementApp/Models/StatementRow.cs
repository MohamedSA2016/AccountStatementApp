namespace AccountStatementApp.Models
{
    public class StatementRow
    {
        public int BalanceId { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public decimal Prev_Balance { get; set; }
      
       
        public decimal Debtor { get; set; }
        public decimal Creditor { get; set; }
        public int Id { get; set; }
    }
}