namespace DigitalWallet.API.Repositories
{
    public interface ITransactionRepository
    {
        string? ProcessIncomingTransaction(string bankName);
    }
}
