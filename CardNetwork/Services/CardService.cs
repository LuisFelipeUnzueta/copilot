using CardNetwork.Models;
using System.Text.RegularExpressions;

namespace CardNetwork.Services;

public class CardService : ICardService
{
    public CardValidationResponse ValidateCard(string cardNumber)
    {
        var response = new CardValidationResponse
        {
            IsValid = false,
            Network = CardNetworkType.Unknown
        };

        if (string.IsNullOrWhiteSpace(cardNumber) || 
            !cardNumber.All(char.IsDigit) || 
            cardNumber.Length < 13 || 
            cardNumber.Length > 19)
        {
            return response;
        }

        response.Network = IdentifyNetwork(cardNumber);
        response.IsValid = response.Network != CardNetworkType.Unknown;

        return response;
    }

    private CardNetworkType IdentifyNetwork(string cardNumber)
    {
        // Visa: começa com 4
        if (Regex.IsMatch(cardNumber, @"^4"))
        {
            return CardNetworkType.Visa;
        }

        // Mastercard: começa com 51-55 ou 2221-2720
        if (Regex.IsMatch(cardNumber, @"^(5[1-5]|2(22[1-9]|2[3-9]\d|[3-6]\d{2}|7[0-1]\d|720))"))
        {
            return CardNetworkType.Mastercard;
        }

        // American Express: começa com 34 ou 37
        if (Regex.IsMatch(cardNumber, @"^3[47]"))
        {
            return CardNetworkType.AmericanExpress;
        }

        // Discover: começa com 6011, 622126-622925, 644-649, ou 65
        if (Regex.IsMatch(cardNumber, @"^(6011|65|64[4-9])"))
        {
            return CardNetworkType.Discover;
        }

        // Diners Club: começa com 36, 38 ou 300-305
        if (Regex.IsMatch(cardNumber, @"^(36|38|30[0-5])"))
        {
            return CardNetworkType.DinersClub;
        }

        // JCB: começa com 3528-3589
        if (Regex.IsMatch(cardNumber, @"^35(2[8-9]|[3-8]\d)"))
        {
            return CardNetworkType.JCB;
        }

        // Elo: começa com vários prefixos específicos
        if (Regex.IsMatch(cardNumber, @"^(4011|4312|4389|4514|4576|5041|5066|5067|509|6277|6362|6363|650|6516|6550)"))
        {
            return CardNetworkType.Elo;
        }

        return CardNetworkType.Unknown;
    }
}
