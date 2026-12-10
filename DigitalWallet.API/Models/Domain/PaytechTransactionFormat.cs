namespace DigitalWallet.API.Models.Domain
{
    public class PaytechTransactionFormat : TransactionFormatParent
    {
        public DateOnly Date { get; set; }
        public int Amount_pounds { get; set; }
        public int Amount_piasters { get; set; }
        public string Reference { get; set; }
        public KeyValuePair<string, string> KeyValuePair { get; set; }
    }
}
