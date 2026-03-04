using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class FeedsController : ControllerBase
{
    private readonly IFeedService _feedService;
    public FeedsController(IFeedService feedService) => _feedService = feedService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>POST /api/v1/feeds — Replaces msgType 4 (POST_FEED)</summary>
    [HttpPost]
    public async Task<ActionResult<FeedDto>> Create(CreateFeedRequest request)
    {
        return Created("", await _feedService.CreateAsync(UserId, request));
    }

    /// <summary>GET /api/v1/feeds — Replaces msgType 8 (GET_FEED_LIST)</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<FeedDto>>> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _feedService.GetFeedAsync(UserId, page, pageSize));
    }

    /// <summary>POST /api/v1/feeds/{id}/like — Replaces msgType 11 (HIT_FEED) - Idempotent</summary>
    [HttpPost("{id:guid}/like")]
    public async Task<ActionResult<LikeActionResponse>> Like(Guid id)
    {
        var result = await _feedService.LikeAsync(id, UserId);
        return Ok(result);
    }

    /// <summary>POST /api/v1/feeds/{id}/unlike — Remove like (idempotent)</summary>
    [HttpPost("{id:guid}/unlike")]
    public async Task<ActionResult<UnlikeActionResponse>> Unlike(Guid id)
    {
        var result = await _feedService.UnlikeAsync(id, UserId);
        return Ok(result);
    }

    /// <summary>POST /api/v1/feeds/{id}/comments — Replaces msgType 10 (COMMENT_FEED)</summary>
    [HttpPost("{id:guid}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(Guid id, CreateCommentRequest request)
    {
        return Created("", await _feedService.AddCommentAsync(id, UserId, request));
    }

    /// <summary>GET /api/v1/feeds/{id}/comments — Get comments for a feed post</summary>
    [HttpGet("{id:guid}/comments")]
    public async Task<ActionResult<List<CommentDto>>> GetComments(Guid id)
    {
        return Ok(await _feedService.GetCommentsAsync(id));
    }

    /// <summary>DELETE /api/v1/feeds/{id}</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _feedService.DeleteAsync(id, UserId);
        return NoContent();
    }
}
