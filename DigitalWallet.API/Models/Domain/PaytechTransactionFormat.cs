namespace DigitalWallet.API.Models.Domain
{
    public class PaytechTransactionFormat 
    {
        public DateOnly Date { get; set; }
        public Decimal Amount { get; set; }
        public string Reference { get; set; }
        public Dictionary<string, string> KeyValuePair { get; set; }
    }
}
