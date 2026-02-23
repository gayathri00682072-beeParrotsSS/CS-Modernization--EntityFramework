using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>GET /api/v1/users/me — Replaces msgType 14 (GET_USER_PROFILE)</summary>
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var user = await _userService.GetByIdAsync(UserId);
        return user == null ? NotFound() : Ok(user);
    }

    /// <summary>GET /api/v1/users/{id} — Replaces msgType 14</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var user = await _userService.GetByIdAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    /// <summary>PUT /api/v1/users/me — Replaces msgType 15 (EDIT_USER_PROFILE)</summary>
    [HttpPut("me")]
    public async Task<ActionResult<UserDto>> UpdateProfile(UpdateProfileRequest request)
    {
        var result = await _userService.UpdateProfileAsync(UserId, request);
        return Ok(result);
    }

    /// <summary>GET /api/v1/users/{id}/stats — Replaces msgType 145 (GET_USER_MATCHES_RUNS_WICKETS)</summary>
    [HttpGet("{id:guid}/stats")]
    public async Task<ActionResult<PlayerStatsDto>> GetPlayerStats(Guid id)
    {
        var stats = await _userService.GetPlayerStatsAsync(id);
        return stats == null ? NotFound() : Ok(stats);
    }

    /// <summary>GET /api/v1/users/top-batsmen — Replaces msgType 115 (TOP_BATSMAN)</summary>
    [HttpGet("top-batsmen")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResponse<PlayerStatsDto>>> GetTopBatsmen([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _userService.GetTopBatsmenAsync(page, pageSize));
    }

    /// <summary>GET /api/v1/users/top-bowlers — Replaces msgType 116 (TOP_BOWLERS)</summary>
    [HttpGet("top-bowlers")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResponse<PlayerStatsDto>>> GetTopBowlers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _userService.GetTopBowlersAsync(page, pageSize));
    }

    /// <summary>GET /api/v1/users/compare?user1={id}&user2={id} — Replaces msgType 156 (PLAYER_COMPARISION)</summary>
    [HttpGet("compare")]
    [AllowAnonymous]
    public async Task<ActionResult<List<PlayerStatsDto>>> ComparePlayers([FromQuery] Guid user1, [FromQuery] Guid user2)
    {
        return Ok(await _userService.ComparePlayersAsync(user1, user2));
    }

    /// <summary>POST /api/v1/users/me/avatar — Upload profile image</summary>
    [HttpPost("me/avatar")]
    public async Task<ActionResult<object>> UploadAvatar(IFormFile file)
    {
        var url = await _userService.UploadProfileImageAsync(UserId, file.OpenReadStream(), file.FileName);
        return Ok(new { imageUrl = url });
    }
}
