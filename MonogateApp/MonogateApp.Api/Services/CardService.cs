using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Constants;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public class CardService(ICardRepository cardRepository) : ICardService
{
    public async Task<IReadOnlyList<CardDto>> GetStarterCardsAsync()
    {
        var cards = await cardRepository.GetByIdsAsync(StarterCards.Ids);
        return [.. cards.Select(CardMapper.ToDto)];
    }
}