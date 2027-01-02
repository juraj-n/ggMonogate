using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/campaigns/mine/monsters")]
public class MonsterController(IMonsterService monsterService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MonsterSummaryDto>>> GetAll()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var monsters = await monsterService.GetAllAsync(userId);
        return monsters is null ? NotFound() : Ok(monsters);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MonsterDetailsDto>> GetDetails(int id)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var monster = await monsterService.GetDetailsAsync(id, userId);
        return monster is null ? NotFound() : Ok(monster);
    }

    [HttpGet("deck-options")]
    public async Task<ActionResult<List<CardDto>>> GetDeckOptions()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cards = await monsterService.GetDeckOptionsAsync(userId);
        return cards is null ? NotFound() : Ok(cards);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateMonsterRequestDto request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await monsterService.CreateAsync(userId, request);

        return result.Error switch
        {
            CreateMonsterError.NoCampaign => NotFound(),
            CreateMonsterError.NameTaken => Conflict("A monster with this name already exists."),
            CreateMonsterError.InvalidCard => BadRequest("The deck contains a card that can't be used."),
            _ => CreatedAtAction(nameof(GetDetails), new { id = result.MonsterId }, result.MonsterId)
        };
    }

    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return await monsterService.SetImageAsync(id, userId, file) switch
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