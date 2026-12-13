namespace DigitalWallet.API.Models.Domain
{
    public class AcmeTransactionFormat 
    {
        public int Amount_pounds { get; set; }
        public Decimal Amount { get; set; }
        public string Reference { get; set; }
        public DateOnly Date { get; set; }
    }
}
