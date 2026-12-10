using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Repositories
{
    public class SQLTransactionRepository : ITransactionRepository
    {
        public string? ProcessIncomingTransaction(string bankName)
        {
            #region horrible code but it's just a start
            string lowerCaseBankName = bankName.ToLower();
            if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessPaytechBank();
            }
            else if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessAcmeBank();
            }
            #endregion

            return null;
        }

        #region Just a start, these should be added to some generic architecture
        private string ProcessPaytechBank()
        {
            return "paytech";
        }

        private string ProcessAcmeBank()
        {
            return "acme";
        }
        #endregion
    }
}
