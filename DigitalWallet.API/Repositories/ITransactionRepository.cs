using DigitalWallet.API.Models.Domain;
using System.Text.Json;

namespace DigitalWallet.API.Repositories
{
    public interface ITransactionRepository
    {
        TransactionFormatParent? ProcessIncomingTransaction(string jsonElement, string bankName);
    }
}
