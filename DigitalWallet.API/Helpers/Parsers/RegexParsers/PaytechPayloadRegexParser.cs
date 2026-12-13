using DigitalWallet.API.Models.Domain;
using DigitalWallet.API.Models.DTO;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DigitalWallet.API.Helpers.Parsers.RegexParsers
{
    public partial class PaytechPayloadRegexParser : IRegexParser
    {
        [GeneratedRegex(@"\A(?<Date>\d{8})(?<Amount>\d+,\d{2})#(?<Reference>[^#]+)#(?<Metadata>(?<Key>[^/#]+)/(?<Value>[^/#]+)(?:/(?<Key>[^/#]+)/(?<Value>[^/#]+))*)\z")]
        private partial Regex PaytechRegex();

        public TransactionFormatParent? Parse(string input)
        {
            var match = PaytechRegex().Match(input);
            return ProcessPaytechBank(match);
        }

        private TransactionFormatParent? ProcessPaytechBank(Match match)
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
            if (!match.Success)
                return null;

            if (!DateOnly.TryParseExact(
                match.Groups["Date"].Value,
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
                return null;

            if (!decimal.TryParse(
                match.Groups["Amount"].Value,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.GetCultureInfo("fr-FR"),
                out var amount))
                return null;

            var metadata = new Dictionary<string, string>();

            var keys = match.Groups["Key"].Captures;
            var values = match.Groups["Value"].Captures;

            for (int i = 0; i < keys.Count; i++)
            {
                metadata[keys[i].Value] = values[i].Value;
            }

            var reference = match.Groups["Reference"].Value;
            return new PaytechTransactionDTO
            {
                Date = date,
                Amount = amount,
                Reference = reference,
                KeyValuePair = metadata,
            };
        }

    }
}
