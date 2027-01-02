using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/campaigns/mine/cards")]
public class CampaignCardController(ICampaignCardService cardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CardDto>>> GetAll()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cards = await cardService.GetByOwnerAsync(userId);
        return cards is null ? NotFound() : Ok(cards);
    }

    [HttpPost]
    public async Task<ActionResult<CardDto>> Create(CreateCardRequestDto request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var error = CardValidator.Validate(request);

        if (error is not null)
        {
            return BadRequest(error);
        }

        var result = await cardService.CreateAsync(userId, request);

        if (result.IsNameTaken)
        {
            return Conflict("A card with this name already exists.");
        }

        return result.Card is null ? NotFound() : CreatedAtAction(nameof(GetAll), result.Card);
    }

    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return await cardService.SetImageAsync(id, userId, file) switch
        {
            ImageUploadResult.Success => NoContent(),
            ImageUploadResult.NotFound => NotFound(),
            ImageUploadResult.InvalidPicture => BadRequest("The picture is not a valid PNG or JPG."),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "The picture could not be saved.")
        };
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.TryParse(claim?.Value, out userId);
    }
}