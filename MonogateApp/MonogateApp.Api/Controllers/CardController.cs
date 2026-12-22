using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/cards")]
public class CardController(ICardService cardService) : ControllerBase
{
    [HttpGet("starter")]
    public async Task<ActionResult<IReadOnlyList<CardDto>>> GetStarterCards() =>
        Ok(await cardService.GetStarterCardsAsync());
}