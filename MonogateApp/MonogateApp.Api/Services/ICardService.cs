using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public interface ICardService
{
    Task<IReadOnlyList<CardDto>> GetStarterCardsAsync();
}