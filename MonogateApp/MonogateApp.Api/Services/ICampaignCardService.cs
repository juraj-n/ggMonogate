using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public enum CardImageResult
{
    Success,
    CardNotFound,
    InvalidPicture,
    SaveFailed
}

public record CreateCardResult(CardDto? Card, bool IsNameTaken = false);

public interface ICampaignCardService
{
    // Returns null if the user has no campaign
    Task<List<CardDto>?> GetByOwnerAsync(int ownerUserId);

    Task<CreateCardResult> CreateAsync(int ownerUserId, CreateCardRequestDto request);

    Task<CardImageResult> SetImageAsync(int cardId, int ownerUserId, IFormFile file);
}