using DigitalWallet.API.Models.Domain;
using DigitalWallet.API.Models.DTO;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DigitalWallet.API.Helpers.Parsers.RegexParsers
{
    public partial class AcmePayloadRegexParser : IRegexParser
    {
        [GeneratedRegex(@"\A(?<Amount>\d+,\d{2})//(?<Reference>[^/]+)//(?<Date>\d{8})\z")]
        private partial Regex AcmeRegex();

        public TransactionFormatParent? Parse(string input)
        {
            var match = AcmeRegex().Match(input);
            return ProcessPaytechBank(match);
        }

        private TransactionFormatParent? ProcessPaytechBank(Match match)
        {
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
