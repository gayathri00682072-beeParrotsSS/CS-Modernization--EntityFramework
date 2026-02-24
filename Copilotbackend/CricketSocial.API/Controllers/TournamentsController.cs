using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService _tournamentService;
    public TournamentsController(ITournamentService tournamentService) => _tournamentService = tournamentService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>POST /api/v1/tournaments — Replaces msgType 100 (CREATE_TOURNAMENT)</summary>
    [HttpPost]
    public async Task<ActionResult<TournamentDto>> Create(CreateTournamentRequest request)
    {
        var result = await _tournamentService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>GET /api/v1/tournaments/{id} — Replaces msgType 162 (TOURNAMENT_DETAILS)</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<TournamentDto>> GetById(Guid id)
    {
        var result = await _tournamentService.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>GET /api/v1/tournaments/board/{boardId} — Replaces msgType 161</summary>
    [HttpGet("board/{boardId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResponse<TournamentDto>>> GetByBoard(Guid boardId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _tournamentService.GetByBoardAsync(boardId, page, pageSize));
    }

    /// <summary>GET /api/v1/tournaments/upcoming — Replaces msgType 141 (GET_UPCOMING_TOURNAMENT_DETAILS)</summary>
    [HttpGet("upcoming")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResponse<TournamentDto>>> GetUpcoming([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _tournamentService.GetUpcomingAsync(page, pageSize));
    }

    /// <summary>POST /api/v1/tournaments/matches — Replaces msgType 102 (CREATE_SCHEDULE)</summary>
    [HttpPost("matches")]
    public async Task<ActionResult<MatchDto>> CreateMatch(CreateMatchRequest request)
    {
        return Created("", await _tournamentService.CreateMatchAsync(UserId, request));
    }

    /// <summary>GET /api/v1/tournaments/{id}/matches — Replaces msgType 104 (GET_TOURNAMENT_SCHEDULE_LIST)</summary>
    [HttpGet("{id:guid}/matches")]
    [AllowAnonymous]
    public async Task<ActionResult<List<MatchDto>>> GetMatches(Guid id)
    {
        return Ok(await _tournamentService.GetMatchesByTournamentAsync(id));
    }

    /// <summary>DELETE /api/v1/tournaments/matches/{matchId} — Replaces msgType 203 (CANCEL_GAME)</summary>
    [HttpDelete("matches/{matchId:guid}")]
    public async Task<IActionResult> CancelMatch(Guid matchId)
    {
        await _tournamentService.CancelMatchAsync(matchId, UserId);
        return NoContent();
    }
}
