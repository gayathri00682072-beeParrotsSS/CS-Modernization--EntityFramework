using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/boards/{boardId:guid}")]
[Authorize]
public class BoardDetailController : ControllerBase
{
    private readonly IBoardDetailService _svc;
    public BoardDetailController(IBoardDetailService svc) => _svc = svc;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── Board Info ──
    [HttpGet("info")]
    [AllowAnonymous]
    public async Task<IActionResult> GetInfo(Guid boardId) =>
        Ok(await _svc.GetBoardInfoAsync(boardId) ?? new BoardInfoDto(null, null, null, null, null));

    [HttpPut("info")]
    public async Task<IActionResult> UpdateInfo(Guid boardId, UpdateBoardInfoRequest req) =>
        Ok(await _svc.UpdateBoardInfoAsync(boardId, UserId, req));

    // ── Directors ──
    [HttpGet("directors")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDirectors(Guid boardId) =>
        Ok(await _svc.GetDirectorsAsync(boardId));

    [HttpPost("directors")]
    public async Task<IActionResult> AddDirector(Guid boardId, CreateBoardDirectorRequest req) =>
        Ok(await _svc.AddDirectorAsync(boardId, UserId, req));

    [HttpDelete("directors/{directorId:guid}")]
    public async Task<IActionResult> RemoveDirector(Guid boardId, Guid directorId)
    { await _svc.RemoveDirectorAsync(directorId, UserId); return NoContent(); }

    // ── Sponsors ──
    [HttpGet("sponsors")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSponsors(Guid boardId) =>
        Ok(await _svc.GetSponsorsAsync(boardId));

    [HttpPost("sponsors")]
    public async Task<IActionResult> AddSponsor(Guid boardId, CreateBoardSponsorRequest req) =>
        Ok(await _svc.AddSponsorAsync(boardId, UserId, req));

    [HttpDelete("sponsors/{sponsorId:guid}")]
    public async Task<IActionResult> RemoveSponsor(Guid boardId, Guid sponsorId)
    { await _svc.RemoveSponsorAsync(sponsorId, UserId); return NoContent(); }

    // ── Fans ──
    [HttpGet("fans")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFans(Guid boardId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await _svc.GetFansAsync(boardId, page, pageSize));

    // ── Pitch (Board Feed) ──
    [HttpGet("feeds")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeeds(Guid boardId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await _svc.GetBoardFeedsAsync(boardId, page, pageSize));

    [HttpPost("feeds")]
    public async Task<IActionResult> CreateFeed(Guid boardId, CreateBoardFeedRequest req) =>
        Ok(await _svc.CreateBoardFeedAsync(boardId, UserId, req));

    [HttpPost("feeds/{feedId:guid}/like")]
    public async Task<IActionResult> LikeFeed(Guid boardId, Guid feedId)
    { 
        var result = await _svc.LikeBoardFeedAsync(feedId, UserId); 
        return Ok(result); 
    }

    [HttpPost("feeds/{feedId:guid}/unlike")]
    public async Task<IActionResult> UnlikeFeed(Guid boardId, Guid feedId)
    { 
        var result = await _svc.UnlikeBoardFeedAsync(feedId, UserId); 
        return Ok(result); 
    }

    [HttpGet("feeds/{feedId:guid}/comments")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeedComments(Guid boardId, Guid feedId) =>
        Ok(await _svc.GetBoardFeedCommentsAsync(feedId));

    [HttpPost("feeds/{feedId:guid}/comments")]
    public async Task<IActionResult> AddFeedComment(Guid boardId, Guid feedId, CreateBoardFeedCommentRequest req) =>
        Ok(await _svc.AddBoardFeedCommentAsync(feedId, UserId, req));

    [HttpDelete("feeds/{feedId:guid}")]
    public async Task<IActionResult> DeleteFeed(Guid boardId, Guid feedId)
    { await _svc.DeleteBoardFeedAsync(feedId, UserId); return NoContent(); }

    // ── Score ──
    [HttpGet("score")]
    [AllowAnonymous]
    public async Task<IActionResult> GetScore(Guid boardId, [FromQuery] int? year) =>
        Ok(await _svc.GetBoardScoreAsync(boardId, year));

    // ── Squad ──
    [HttpGet("squad")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSquad(Guid boardId, [FromQuery] Guid? tournamentId) =>
        Ok(await _svc.GetSquadAsync(boardId, tournamentId));

    // ── Fan-Of (Following) ──
    [HttpGet("following")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFollowing(Guid boardId) =>
        Ok(await _svc.GetFollowingAsync(boardId));

    [HttpPost("following/{targetBoardId:guid}")]
    public async Task<IActionResult> Follow(Guid boardId, Guid targetBoardId)
    { await _svc.FollowBoardAsync(boardId, targetBoardId, UserId); return Ok(); }

    [HttpDelete("following/{targetBoardId:guid}")]
    public async Task<IActionResult> Unfollow(Guid boardId, Guid targetBoardId)
    { await _svc.UnfollowBoardAsync(boardId, targetBoardId, UserId); return NoContent(); }

    // ── Events ──
    [HttpGet("events")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEvents(Guid boardId, [FromQuery] string? status) =>
        Ok(await _svc.GetEventsAsync(boardId, status));

    [HttpPost("events")]
    public async Task<IActionResult> CreateEvent(Guid boardId, CreateBoardEventRequest req) =>
        Ok(await _svc.CreateEventAsync(boardId, UserId, req));

    [HttpDelete("events/{eventId:guid}")]
    public async Task<IActionResult> DeleteEvent(Guid boardId, Guid eventId)
    { await _svc.DeleteEventAsync(eventId, UserId); return NoContent(); }

    // ── Invite ──
    [HttpPost("invite")]
    public async Task<IActionResult> Invite(Guid boardId, InviteMemberRequest req)
    { await _svc.InviteMemberAsync(boardId, UserId, req); return Ok(new { message = "Invitation sent." }); }

    [HttpGet("buddies/search")]
    public async Task<IActionResult> SearchBuddies([FromQuery] string q) =>
        Ok(await _svc.SearchBuddiesAsync(UserId, q));
}
