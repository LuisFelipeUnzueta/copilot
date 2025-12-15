using CardNetwork.Models;

namespace CardNetwork.Services;

public interface ICardService
{
    CardValidationResponse ValidateCard(string cardNumber);
}
