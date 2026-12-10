namespace DigitalWallet.API.Models.Domain
{
    public class AcmeTransactionFormat : TransactionFormatParent
    {
        public int Amount_pounds { get; set; }
        public int Amount_piasters { get; set; }
        public string Reference { get; set; }
        public DateOnly Date { get; set; }
    }
}
