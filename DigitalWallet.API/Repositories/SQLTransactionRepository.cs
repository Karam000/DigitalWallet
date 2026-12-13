using DigitalWallet.API.Controllers;
using DigitalWallet.API.Helpers.Parsers.RegexParsers;
using DigitalWallet.API.Models.Domain;
using DigitalWallet.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DigitalWallet.API.Repositories
{
    public class SQLTransactionRepository(IServiceProvider _serviceProvider) : ITransactionRepository
    {
        private readonly IServiceProvider serviceProvider = _serviceProvider;
        public TransactionFormatParent? ProcessIncomingTransaction(string payload,string bankName)
        {
            #region horrible code but it's just a start
            string lowerCaseBankName = bankName.ToLower();

            if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessPaytechBank(payload);
            }
            else if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessAcmeBank();
            }
            #endregion

            return null;
        }

        #region Just a start, these should be added to some generic architecture (service)
        private PaytechTransactionDTO? ProcessPaytechBank(string payLoad)
        {

            #region String splitting, will eventually work but I like Regex better
            //var stringPayload = payLoad.Deserialize<string>();
            //string[] splits = stringPayload.Split(',');

            //DateOnly.TryParse(splits[0], out DateOnly dateDTO);
            //int.TryParse(splits[1], out int poundsDTO);
            //int.TryParse(splits[2], out int piastersDTO);
            //var kv = (KeyValuePair)splits[4];

            //KeyValuePair<string, string> x = splits[]

            //var payTechDTO = new PaytechTransactionDTO()
            //{
            //    Date = dateDto,
            //    Amount = splits[1],
            //    Amount_piasters =,
            //    Reference =,
            //    KeyValuePair

            //} 
            #endregion

            var PaytechParser = serviceProvider.GetRequiredKeyedService<IRegexParser>("Paytech");
          
            var match = PaytechParser.Parse(payLoad);

            return match as PaytechTransactionDTO;
        }

        private TransactionFormatParent? ProcessAcmeBank()
        {
            return null;
        }

        
        #endregion
    }
}
