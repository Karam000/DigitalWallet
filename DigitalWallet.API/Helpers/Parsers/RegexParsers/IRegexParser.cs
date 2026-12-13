using DigitalWallet.API.Models.Domain;
using System.Text.RegularExpressions;

namespace DigitalWallet.API.Helpers.Parsers.RegexParsers
{
    public interface IRegexParser
    {
        TransactionFormatParent? Parse(string input);
    }
}
