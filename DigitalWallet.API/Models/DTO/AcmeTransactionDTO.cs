using DigitalWallet.API.Models.Domain;

namespace DigitalWallet.API.Models.DTO
{
    public class AcmeTransactionDTO : TransactionFormatParent
    {
        public Decimal Amount { get; set; }
        public string Reference { get; set; }
        public DateOnly Date { get; set; }
    }
}
