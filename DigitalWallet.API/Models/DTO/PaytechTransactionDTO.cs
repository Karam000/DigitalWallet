using DigitalWallet.API.Models.Domain;

namespace DigitalWallet.API.Models.DTO
{
    public class PaytechTransactionDTO : TransactionFormatParent
    {
        public DateOnly Date { get; set; }
        public Decimal Amount { get; set; }
        public string Reference { get; set; }
        public Dictionary<string, string> KeyValuePair { get; set; }
    }
}
