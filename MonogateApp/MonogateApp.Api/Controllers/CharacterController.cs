using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/campaigns")]
public class CampaignController(ICampaignService campaignService) : ControllerBase
{
    [HttpGet("mine")]
    public async Task<ActionResult<CampaignDto>> GetMine()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var campaign = await campaignService.GetByOwnerAsync(userId);
        return campaign is null ? NotFound() : Ok(campaign);
    }

    [HttpPost]
    public async Task<ActionResult<CampaignDto>> Create(CreateCampaignRequestDto request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        if (request.Name.Trim().Length < CampaignRules.NameMinLength)
        {
            return BadRequest(
                $"Name must have at least {CampaignRules.NameMinLength} characters.");
        }

        var campaign = await campaignService.CreateAsync(userId, request.Name);

        return campaign is null
            ? Conflict("You already have a campaign.")
            : CreatedAtAction(nameof(GetMine), campaign);
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.TryParse(claim?.Value, out userId);
    }
}