using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class RostersController : ControllerBase
{
    private readonly IRosterService _rosterService;
    public RostersController(IRosterService rosterService) => _rosterService = rosterService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>POST /api/v1/rosters — Replaces msgType 47 (CREATE_ROSTER)</summary>
    [HttpPost]
    public async Task<ActionResult<RosterDto>> Create(CreateRosterRequest request)
    {
        var result = await _rosterService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>GET /api/v1/rosters/{id} — Replaces msgType 48 (GET_ROSTER_DETAILS_BY_ID)</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<RosterDto>> GetById(Guid id)
    {
        var result = await _rosterService.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>GET /api/v1/rosters/board/{boardId} — Get rosters for a board</summary>
    [HttpGet("board/{boardId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<List<RosterDto>>> GetByBoard(Guid boardId)
    {
        return Ok(await _rosterService.GetByBoardAsync(boardId));
    }

    /// <summary>POST /api/v1/rosters/{id}/members — Add member to roster</summary>
    [HttpPost("{id:guid}/members")]
    public async Task<ActionResult<RosterMemberDto>> AddMember(Guid id, AddRosterMemberRequest request)
    {
        return Created("", await _rosterService.AddMemberAsync(id, request));
    }

    /// <summary>PUT /api/v1/rosters/members/{memberId}/status — Replaces msgType 196-202 (Accept/Reject)</summary>
    [HttpPut("members/{memberId:guid}/status")]
    public async Task<IActionResult> UpdateMemberStatus(Guid memberId, [FromBody] string status)
    {
        await _rosterService.UpdateMemberStatusAsync(memberId, status);
        return Ok();
    }

    /// <summary>DELETE /api/v1/rosters/{id}/members/{userId} — Replaces msgType 67 (REMOVE_ROSTER_MEMBER)</summary>
    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, Guid userId)
    {
        await _rosterService.RemoveMemberAsync(id, userId);
        return NoContent();
    }

    /// <summary>DELETE /api/v1/rosters/{id} — Replaces msgType 62 (DELETE_ROSTER)</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _rosterService.DeleteAsync(id, UserId);
        return NoContent();
    }
}
