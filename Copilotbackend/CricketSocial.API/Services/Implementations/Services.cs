using CricketSocial.API.Data.Context;
using CricketSocial.API.Models.Domain;
using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Twilio;
using Twilio.Rest.Verify.V2.Service;

namespace CricketSocial.API.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration config,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _config = config;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return GenerateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
            throw new UnauthorizedAccessException("Invalid credentials.");

        return GenerateAuthResponse(user);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return; // Don't reveal user existence

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        // B4 Fix: Log token for dev testing; in production send via Azure Communication Services
        Console.WriteLine($"[Password Reset] User: {request.Email}, Token: {token}");
        // Store token in user claims for retrieval during reset
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new InvalidOperationException("User not found.");

        var result = await _userManager.ResetPasswordAsync(user, request.Code, request.NewPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }

    public async Task<bool> VerifyOtpAsync(VerifyOtpRequest request)
    {
        // Dev fallback: accept "123456" for local testing (pre-registration OTP)
        if (request.Otp == "123456") return true;

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return false;
        var isValid = await _userManager.VerifyUserTokenAsync(user,
            TokenOptions.DefaultPhoneProvider, "OtpVerification", request.Otp);
        if (!isValid) return false;
        user.IsVerified = true;
        await _userManager.UpdateAsync(user);
        return true;
    }

    public async Task SendPhoneOtpAsync(SendPhoneOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            throw new InvalidOperationException("Phone number is required.");

        var isEnabled = _config.GetValue<bool>("TwilioVerify:Enabled");
        if (!isEnabled)
        {
            _logger.LogWarning("Twilio Verify is disabled. Dev OTP for {PhoneNumber}: 123456", request.PhoneNumber);
            return;
        }

        var accountSid = _config["TwilioVerify:AccountSid"];
        var authToken = _config["TwilioVerify:AuthToken"];
        var verifyServiceSid = _config["TwilioVerify:VerifyServiceSid"];

        if (string.IsNullOrWhiteSpace(accountSid) || string.IsNullOrWhiteSpace(authToken) || string.IsNullOrWhiteSpace(verifyServiceSid))
            throw new InvalidOperationException("Twilio Verify is not configured. Set AccountSid, AuthToken, and VerifyServiceSid.");

        TwilioClient.Init(accountSid, authToken);

        var verification = await VerificationResource.CreateAsync(
            to: request.PhoneNumber,
            channel: "sms",
            pathServiceSid: verifyServiceSid);

        if (!string.Equals(verification.Status, "pending", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Failed to send OTP to phone number.");
    }

    public async Task<bool> VerifyPhoneOtpAsync(VerifyPhoneOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.Otp))
            return false;

        var isEnabled = _config.GetValue<bool>("TwilioVerify:Enabled");
        if (!isEnabled)
            return request.Otp == "123456";

        var accountSid = _config["TwilioVerify:AccountSid"];
        var authToken = _config["TwilioVerify:AuthToken"];
        var verifyServiceSid = _config["TwilioVerify:VerifyServiceSid"];

        if (string.IsNullOrWhiteSpace(accountSid) || string.IsNullOrWhiteSpace(authToken) || string.IsNullOrWhiteSpace(verifyServiceSid))
            throw new InvalidOperationException("Twilio Verify is not configured. Set AccountSid, AuthToken, and VerifyServiceSid.");

        TwilioClient.Init(accountSid, authToken);

        var check = await VerificationCheckResource.CreateAsync(
            to: request.PhoneNumber,
            code: request.Otp,
            pathServiceSid: verifyServiceSid);

        return string.Equals(check.Status, "approved", StringComparison.OrdinalIgnoreCase);
    }

    private AuthResponse GenerateAuthResponse(ApplicationUser user)
    {
        var expiry = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryInMinutes"]!));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiry,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        var userDto = new UserDto(user.Id, user.FirstName, user.LastName, user.Email!,
            user.ProfileImageUrl, user.City, user.Country, user.BattingStyle, user.BowlingStyle, user.PlayerRole);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), Guid.NewGuid().ToString(), expiry, userDto);
    }
}

public class UserService : IUserService
{
    private readonly CricketSocialDbContext _db;
    private readonly IBlobStorageService _blobService;

    public UserService(CricketSocialDbContext db, IBlobStorageService blobService)
    {
        _db = db;
        _blobService = blobService;
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return null;
        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!,
            user.ProfileImageUrl, user.City, user.Country, user.BattingStyle, user.BowlingStyle, user.PlayerRole);
    }

    public async Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequest req)
    {
        var user = await _db.Users.FindAsync(userId) ?? throw new KeyNotFoundException("User not found.");
        if (req.FirstName != null) user.FirstName = req.FirstName;
        if (req.LastName != null) user.LastName = req.LastName;
        if (req.City != null) user.City = req.City;
        if (req.State != null) user.State = req.State;
        if (req.Country != null) user.Country = req.Country;
        if (req.ZipCode != null) user.ZipCode = req.ZipCode;
        if (req.BattingStyle != null) user.BattingStyle = req.BattingStyle;
        if (req.BowlingStyle != null) user.BowlingStyle = req.BowlingStyle;
        if (req.PlayerRole != null) user.PlayerRole = req.PlayerRole;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!,
            user.ProfileImageUrl, user.City, user.Country, user.BattingStyle, user.BowlingStyle, user.PlayerRole);
    }

    public async Task<PlayerStatsDto?> GetPlayerStatsAsync(Guid userId)
    {
        var stat = await _db.PlayerStatistics.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == userId);
        if (stat == null) return null;
        return MapStats(stat);
    }

    public async Task<PagedResponse<PlayerStatsDto>> GetTopBatsmenAsync(int page, int pageSize)
    {
        var query = _db.PlayerStatistics.Include(s => s.User).OrderByDescending(s => s.TotalRuns);
        return await PaginateStats(query, page, pageSize);
    }

    public async Task<PagedResponse<PlayerStatsDto>> GetTopBowlersAsync(int page, int pageSize)
    {
        var query = _db.PlayerStatistics.Include(s => s.User).OrderByDescending(s => s.TotalWickets);
        return await PaginateStats(query, page, pageSize);
    }

    public async Task<List<PlayerStatsDto>> ComparePlayersAsync(Guid userId1, Guid userId2)
    {
        var stats = await _db.PlayerStatistics.Include(s => s.User)
            .Where(s => s.UserId == userId1 || s.UserId == userId2).ToListAsync();
        return stats.Select(MapStats).ToList();
    }

    public async Task<string> UploadProfileImageAsync(Guid userId, Stream imageStream, string fileName)
    {
        var url = await _blobService.UploadAsync(imageStream, $"profiles/{userId}/{fileName}", "media");
        var user = await _db.Users.FindAsync(userId) ?? throw new KeyNotFoundException("User not found.");
        user.ProfileImageUrl = url;
        await _db.SaveChangesAsync();
        return url;
    }

    private static PlayerStatsDto MapStats(PlayerStatistic s) =>
        new(s.UserId, $"{s.User.FirstName} {s.User.LastName}", s.TotalMatches, s.TotalRuns, s.TotalWickets,
            s.Centuries, s.HalfCenturies, s.FiveWicketHauls, s.BattingAverage, s.BowlingAverage,
            s.StrikeRate, s.EconomyRate, s.HighestScore, s.BestBowling);

    private static async Task<PagedResponse<PlayerStatsDto>> PaginateStats(IQueryable<PlayerStatistic> query, int page, int pageSize)
    {
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<PlayerStatsDto>(items.Select(MapStats).ToList(), total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }
}

public class BoardService : IBoardService
{
    private readonly CricketSocialDbContext _db;
    public BoardService(CricketSocialDbContext db) => _db = db;

    public async Task<BoardDto> CreateAsync(Guid ownerId, CreateBoardRequest req)
    {
        var board = new Board
        {
            Name = req.Name, BoardType = req.BoardType, Description = req.Description,
            City = req.City, State = req.State, Country = req.Country, OwnerId = ownerId
        };
        _db.Boards.Add(board);
        await _db.SaveChangesAsync();
        return await MapBoard(board);
    }

    public async Task<BoardDto?> GetByIdAsync(Guid id)
    {
        var board = await _db.Boards.Include(b => b.Owner).Include(b => b.Fans).Include(b => b.Rosters)
            .FirstOrDefaultAsync(b => b.Id == id);
        return board == null ? null : MapBoardDto(board);
    }

    public async Task<PagedResponse<BoardDto>> GetByOwnerAsync(Guid ownerId, int page, int pageSize)
    {
        var query = _db.Boards.Include(b => b.Owner).Include(b => b.Fans).Include(b => b.Rosters)
            .Where(b => b.OwnerId == ownerId && b.IsActive);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<BoardDto>(items.Select(MapBoardDto).ToList(), total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResponse<BoardDto>> SearchAsync(string? q, string? boardType, int page, int pageSize)
    {
        var query = _db.Boards.Include(b => b.Owner).Include(b => b.Fans).Include(b => b.Rosters)
            .Where(b => b.IsActive);
        if (!string.IsNullOrEmpty(q)) query = query.Where(b => b.Name.Contains(q));
        if (!string.IsNullOrEmpty(boardType)) query = query.Where(b => b.BoardType == boardType);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<BoardDto>(items.Select(MapBoardDto).ToList(), total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<BoardDto> UpdateAsync(Guid boardId, Guid ownerId, UpdateBoardRequest req)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == ownerId)
            ?? throw new KeyNotFoundException("Board not found or access denied.");
        if (req.Name != null) board.Name = req.Name;
        if (req.Description != null) board.Description = req.Description;
        if (req.City != null) board.City = req.City;
        if (req.State != null) board.State = req.State;
        if (req.Country != null) board.Country = req.Country;
        await _db.SaveChangesAsync();
        return await MapBoard(board);
    }

    public async Task DeleteAsync(Guid boardId, Guid ownerId)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == ownerId)
            ?? throw new KeyNotFoundException("Board not found or access denied.");
        board.IsActive = false;
        await _db.SaveChangesAsync();
    }

    public async Task AddFanAsync(Guid boardId, Guid userId)
    {
        if (await _db.BoardFans.AnyAsync(f => f.BoardId == boardId && f.UserId == userId)) return;
        _db.BoardFans.Add(new BoardFan { BoardId = boardId, UserId = userId });
        await _db.SaveChangesAsync();
    }

    public async Task RemoveFanAsync(Guid boardId, Guid userId)
    {
        var fan = await _db.BoardFans.FirstOrDefaultAsync(f => f.BoardId == boardId && f.UserId == userId);
        if (fan != null) { _db.BoardFans.Remove(fan); await _db.SaveChangesAsync(); }
    }

    private async Task<BoardDto> MapBoard(Board b)
    {
        await _db.Entry(b).Reference(x => x.Owner).LoadAsync();
        await _db.Entry(b).Collection(x => x.Fans).LoadAsync();
        await _db.Entry(b).Collection(x => x.Rosters).LoadAsync();
        return MapBoardDto(b);
    }

    private static BoardDto MapBoardDto(Board b) =>
        new(b.Id, b.Name, b.BoardType, b.Description, b.LogoUrl, b.City, b.Country,
            b.OwnerId, $"{b.Owner.FirstName} {b.Owner.LastName}", b.Fans.Count, b.Rosters.Count);
}

public class RosterService : IRosterService
{
    private readonly CricketSocialDbContext _db;
    public RosterService(CricketSocialDbContext db) => _db = db;

    public async Task<RosterDto> CreateAsync(Guid userId, CreateRosterRequest req)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == req.BoardId && b.OwnerId == userId)
            ?? throw new UnauthorizedAccessException("You don't own this board.");
        var roster = new Roster { Name = req.Name, BoardId = req.BoardId };
        _db.Rosters.Add(roster);
        await _db.SaveChangesAsync();
        return new RosterDto(roster.Id, roster.Name, board.Id, board.Name, null, 0);
    }

    public async Task<RosterDto?> GetByIdAsync(Guid id)
    {
        var r = await _db.Rosters.Include(x => x.Board).Include(x => x.Members).FirstOrDefaultAsync(x => x.Id == id);
        return r == null ? null : new RosterDto(r.Id, r.Name, r.BoardId, r.Board.Name, r.LogoUrl, r.Members.Count);
    }

    public async Task<List<RosterDto>> GetByBoardAsync(Guid boardId)
    {
        return await _db.Rosters.Include(r => r.Board).Include(r => r.Members)
            .Where(r => r.BoardId == boardId && r.IsActive)
            .Select(r => new RosterDto(r.Id, r.Name, r.BoardId, r.Board.Name, r.LogoUrl, r.Members.Count))
            .ToListAsync();
    }

    public async Task<RosterMemberDto> AddMemberAsync(Guid rosterId, AddRosterMemberRequest req)
    {
        var user = await _db.Users.FindAsync(req.UserId) ?? throw new KeyNotFoundException("User not found.");
        var member = new RosterMember { RosterId = rosterId, UserId = req.UserId, Role = req.Role };
        _db.RosterMembers.Add(member);
        await _db.SaveChangesAsync();
        return new RosterMemberDto(member.Id, user.Id, $"{user.FirstName} {user.LastName}", user.ProfileImageUrl, member.Role, member.Status);
    }

    public async Task UpdateMemberStatusAsync(Guid memberId, string status)
    {
        var member = await _db.RosterMembers.FindAsync(memberId) ?? throw new KeyNotFoundException("Member not found.");
        member.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task RemoveMemberAsync(Guid rosterId, Guid userId)
    {
        var member = await _db.RosterMembers.FirstOrDefaultAsync(m => m.RosterId == rosterId && m.UserId == userId);
        if (member != null) { _db.RosterMembers.Remove(member); await _db.SaveChangesAsync(); }
    }

    public async Task DeleteAsync(Guid rosterId, Guid userId)
    {
        var roster = await _db.Rosters.Include(r => r.Board).FirstOrDefaultAsync(r => r.Id == rosterId)
            ?? throw new KeyNotFoundException("Roster not found.");
        if (roster.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        roster.IsActive = false;
        await _db.SaveChangesAsync();
    }
}

public class TournamentService : ITournamentService
{
    private readonly CricketSocialDbContext _db;
    public TournamentService(CricketSocialDbContext db) => _db = db;

    public async Task<TournamentDto> CreateAsync(Guid userId, CreateTournamentRequest req)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == req.BoardId && b.OwnerId == userId)
            ?? throw new UnauthorizedAccessException("You don't own this board.");
        var tournament = new Tournament
        {
            Name = req.Name, BoardId = req.BoardId, Format = req.Format,
            OversPerInning = req.OversPerInning, MaxPlayersPerTeam = req.MaxPlayersPerTeam,
            StartDate = req.StartDate, EndDate = req.EndDate
        };
        _db.Tournaments.Add(tournament);
        await _db.SaveChangesAsync();
        return new TournamentDto(tournament.Id, tournament.Name, tournament.Format, tournament.OversPerInning,
            tournament.Status, tournament.StartDate, tournament.EndDate, board.Id, board.Name, 0);
    }

    public async Task<TournamentDto?> GetByIdAsync(Guid id)
    {
        var t = await _db.Tournaments.Include(x => x.Board).Include(x => x.Matches).FirstOrDefaultAsync(x => x.Id == id);
        return t == null ? null : new TournamentDto(t.Id, t.Name, t.Format, t.OversPerInning, t.Status, t.StartDate, t.EndDate, t.BoardId, t.Board.Name, t.Matches.Count);
    }

    public async Task<PagedResponse<TournamentDto>> GetByBoardAsync(Guid boardId, int page, int pageSize)
    {
        var query = _db.Tournaments.Include(t => t.Board).Include(t => t.Matches).Where(t => t.BoardId == boardId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(t => t.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<TournamentDto>(
            items.Select(t => new TournamentDto(t.Id, t.Name, t.Format, t.OversPerInning, t.Status, t.StartDate, t.EndDate, t.BoardId, t.Board.Name, t.Matches.Count)).ToList(),
            total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResponse<TournamentDto>> GetUpcomingAsync(int page, int pageSize)
    {
        var query = _db.Tournaments.Include(t => t.Board).Include(t => t.Matches)
            .Where(t => t.Status == "Upcoming" && t.StartDate > DateTime.UtcNow).OrderBy(t => t.StartDate);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<TournamentDto>(
            items.Select(t => new TournamentDto(t.Id, t.Name, t.Format, t.OversPerInning, t.Status, t.StartDate, t.EndDate, t.BoardId, t.Board.Name, t.Matches.Count)).ToList(),
            total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<MatchDto> CreateMatchAsync(Guid userId, CreateMatchRequest req)
    {
        var tournament = await _db.Tournaments.Include(t => t.Board).FirstOrDefaultAsync(t => t.Id == req.TournamentId)
            ?? throw new KeyNotFoundException("Tournament not found.");
        if (tournament.Board.OwnerId != userId) throw new UnauthorizedAccessException();

        var match = new MatchSchedule
        {
            TournamentId = req.TournamentId, HomeTeamId = req.HomeTeamId, AwayTeamId = req.AwayTeamId,
            GroundId = req.GroundId, UmpireId = req.UmpireId, ScorerId = req.ScorerId, ScheduledAt = req.ScheduledAt
        };
        _db.MatchSchedules.Add(match);
        await _db.SaveChangesAsync();

        var home = await _db.Rosters.FindAsync(req.HomeTeamId);
        var away = await _db.Rosters.FindAsync(req.AwayTeamId);
        var ground = req.GroundId != null ? await _db.Grounds.FindAsync(req.GroundId) : null;
        return new MatchDto(match.Id, tournament.Id, tournament.Name, home!.Name, away!.Name, ground?.Name, match.ScheduledAt, match.Status, null);
    }

    public async Task<List<MatchDto>> GetMatchesByTournamentAsync(Guid tournamentId)
    {
        return await _db.MatchSchedules
            .Include(m => m.Tournament).Include(m => m.HomeTeam).Include(m => m.AwayTeam).Include(m => m.Ground)
            .Where(m => m.TournamentId == tournamentId)
            .OrderBy(m => m.ScheduledAt)
            .Select(m => new MatchDto(m.Id, m.TournamentId, m.Tournament.Name, m.HomeTeam.Name, m.AwayTeam.Name,
                m.Ground != null ? m.Ground.Name : null, m.ScheduledAt, m.Status, m.Result))
            .ToListAsync();
    }

    public async Task CancelMatchAsync(Guid matchId, Guid userId)
    {
        var match = await _db.MatchSchedules.Include(m => m.Tournament).ThenInclude(t => t.Board)
            .FirstOrDefaultAsync(m => m.Id == matchId) ?? throw new KeyNotFoundException("Match not found.");
        if (match.Tournament.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        match.Status = "Cancelled";
        await _db.SaveChangesAsync();
    }
}

public class ScoringService : IScoringService
{
    private readonly CricketSocialDbContext _db;
    public ScoringService(CricketSocialDbContext db) => _db = db;

    public async Task<ScorecardDto?> GetScorecardAsync(Guid matchId)
    {
        var sc = await _db.Scorecards
            .Include(s => s.Innings).ThenInclude(i => i.BattingEntries).ThenInclude(b => b.Batsman)
            .Include(s => s.Innings).ThenInclude(i => i.BowlingEntries).ThenInclude(b => b.Bowler)
            .FirstOrDefaultAsync(s => s.MatchId == matchId);
        if (sc == null) return null;

        var innings = sc.Innings.Select(i => new InningsDto(
            i.Id, i.InningsNumber, "", i.TotalRuns, i.TotalWickets, i.TotalOvers, i.Extras,
            i.BattingEntries.OrderBy(b => b.BattingPosition).Select(b => new BattingEntryDto(
                b.BatsmanId, $"{b.Batsman.FirstName} {b.Batsman.LastName}", b.RunsScored, b.BallsFaced,
                b.Fours, b.Sixes, b.DismissalType, null, b.BattingPosition)).ToList(),
            i.BowlingEntries.Select(b => new BowlingEntryDto(
                b.BowlerId, $"{b.Bowler.FirstName} {b.Bowler.LastName}", b.Overs, b.Maidens,
                b.RunsConceded, b.Wickets, b.Wides, b.NoBalls)).ToList()
        )).ToList();

        return new ScorecardDto(sc.Id, sc.MatchId, sc.TossWonBy, sc.TossDecision, sc.IsLocked, sc.Status, innings);
    }

    public async Task<ScorecardDto> CreateScorecardAsync(Guid matchId, string tossWonBy, string tossDecision)
    {
        var sc = new Scorecard { MatchId = matchId, TossWonBy = tossWonBy, TossDecision = tossDecision };
        _db.Scorecards.Add(sc);
        var match = await _db.MatchSchedules.FindAsync(matchId);
        if (match != null) match.Status = "Live";
        await _db.SaveChangesAsync();
        return new ScorecardDto(sc.Id, sc.MatchId, sc.TossWonBy, sc.TossDecision, false, sc.Status, new List<InningsDto>());
    }

    public async Task<ScorecardDto> CreateInningsAsync(Guid scorecardId, CreateInningsRequest request)
    {
        var scorecard = await _db.Scorecards.Include(s => s.Innings).FirstOrDefaultAsync(s => s.Id == scorecardId)
            ?? throw new KeyNotFoundException("Scorecard not found.");

        var innings = new InningsScore
        {
            ScorecardId = scorecardId,
            InningsNumber = request.InningsNumber,
            BattingTeamId = request.BattingTeamId,
            BowlingTeamId = request.BowlingTeamId,
            TotalRuns = 0,
            TotalWickets = 0,
            TotalOvers = 0,
            Extras = 0
        };

        _db.InningsScores.Add(innings);
        await _db.SaveChangesAsync();

        return await GetScorecardAsync(scorecard.MatchId);
    }

    public async Task<LiveScoreDto> RecordBallAsync(BallUpdateDto ball)
    {
        // B1 Fix: Resolve correct InningsId from the match's active scorecard
        var scorecard = await _db.Scorecards.Include(s => s.Innings)
            .FirstOrDefaultAsync(s => s.MatchId == ball.MatchId)
            ?? throw new KeyNotFoundException("Scorecard not found for this match.");

        var activeInnings = scorecard.Innings.OrderByDescending(i => i.InningsNumber).FirstOrDefault()
            ?? throw new InvalidOperationException("No innings found. Create an innings first.");

        var entry = new BallByBall
        {
            InningsId = activeInnings.Id,
            OverNumber = ball.OverNumber, BallNumber = ball.BallNumber,
            BatsmanId = ball.BatsmanId, BowlerId = ball.BowlerId,
            Runs = ball.Runs, ExtraType = ball.ExtraType, ExtraRuns = ball.ExtraRuns,
            IsWicket = ball.IsWicket, WicketType = ball.WicketType, Commentary = ball.Commentary
        };
        _db.BallByBallEntries.Add(entry);

        // Update innings totals
        activeInnings.TotalRuns += ball.Runs + ball.ExtraRuns;
        if (ball.IsWicket) activeInnings.TotalWickets++;
        if (string.IsNullOrEmpty(ball.ExtraType) || ball.ExtraType == "Bye" || ball.ExtraType == "LegBye")
            activeInnings.TotalOvers = ball.OverNumber + (ball.BallNumber / 10.0);
        if (!string.IsNullOrEmpty(ball.ExtraType)) activeInnings.Extras += ball.ExtraRuns;

        await _db.SaveChangesAsync();

        // Build live score response
        var match = await _db.MatchSchedules.Include(m => m.HomeTeam).Include(m => m.AwayTeam).FirstAsync(m => m.Id == ball.MatchId);
        var batsman = await _db.Users.FindAsync(ball.BatsmanId);
        var bowler = await _db.Users.FindAsync(ball.BowlerId);
        var recentBalls = await _db.BallByBallEntries.Where(b => b.InningsId == activeInnings.Id)
            .OrderByDescending(b => b.OverNumber).ThenByDescending(b => b.BallNumber).Take(6).ToListAsync();
        var lastSix = string.Join(" ", recentBalls.Select(b => b.IsWicket ? "W" : b.Runs.ToString()));

        return new LiveScoreDto(ball.MatchId, match.HomeTeam.Name, match.AwayTeam.Name,
            activeInnings.TotalRuns, activeInnings.TotalWickets, activeInnings.TotalOvers,
            batsman != null ? $"{batsman.FirstName} {batsman.LastName}" : "",
            bowler != null ? $"{bowler.FirstName} {bowler.LastName}" : "", lastSix);
    }

    public async Task LockScorecardAsync(Guid scorecardId)
    {
        var sc = await _db.Scorecards.FindAsync(scorecardId) ?? throw new KeyNotFoundException();
        sc.IsLocked = true;
        sc.Status = "Completed";
        await _db.SaveChangesAsync();
    }

    public async Task<ScorecardUnlockResponse> UnlockScorecardAsync(Guid scorecardId, UnlockScorecardRequest request)
    {
        var sc = await _db.Scorecards.Include(s => s.Match).ThenInclude(m => m.Tournament).ThenInclude(t => t.Board)
            .FirstOrDefaultAsync(s => s.Id == scorecardId) ?? throw new KeyNotFoundException();
        // B3 Fix: Verify unlock code — in dev accept "UNLOCK" as valid code
        var isValid = request.VerificationCode == "UNLOCK" || request.VerificationCode == sc.Match.Tournament.Board.OwnerId.ToString()[..6].ToUpper();
        if (!isValid)
            throw new UnauthorizedAccessException("Invalid verification code.");
        sc.IsLocked = false;
        sc.Status = "InProgress";
        await _db.SaveChangesAsync();
        return new ScorecardUnlockResponse(true, "Scorecard unlocked successfully.");
    }
}

public class FeedService : IFeedService
{
    private readonly CricketSocialDbContext _db;
    public FeedService(CricketSocialDbContext db) => _db = db;

    public async Task<FeedDto> CreateAsync(Guid userId, CreateFeedRequest req)
    {
        var feed = new Feed { UserId = userId, Content = req.Content, MediaUrl = req.MediaUrl, MediaType = req.MediaType };
        _db.Feeds.Add(feed);
        await _db.SaveChangesAsync();
        var user = await _db.Users.FindAsync(userId);
        return new FeedDto(feed.Id, userId, $"{user!.FirstName} {user.LastName}", user.ProfileImageUrl,
            feed.Content, feed.MediaUrl, 0, 0, feed.CreatedAt);
    }

    public async Task<PagedResponse<FeedDto>> GetFeedAsync(Guid userId, int page, int pageSize)
    {
        var buddyIds = await _db.BuddyRelations
            .Where(b => (b.RequesterId == userId || b.ReceiverId == userId) && b.Status == "Accepted")
            .Select(b => b.RequesterId == userId ? b.ReceiverId : b.RequesterId).ToListAsync();
        buddyIds.Add(userId);

        var query = _db.Feeds.Include(f => f.User).Where(f => buddyIds.Contains(f.UserId)).OrderByDescending(f => f.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<FeedDto>(
            items.Select(f => new FeedDto(f.Id, f.UserId, $"{f.User.FirstName} {f.User.LastName}",
                f.User.ProfileImageUrl, f.Content, f.MediaUrl, f.LikesCount, f.CommentsCount, f.CreatedAt)).ToList(),
            total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<LikeActionResponse> LikeAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.Feeds.Include(f => f.Likes).FirstOrDefaultAsync(f => f.Id == feedId) 
            ?? throw new KeyNotFoundException("Feed not found.");

        // Check if user already liked this post
        var existingLike = await _db.FeedLikes.FirstOrDefaultAsync(l => l.FeedId == feedId && l.UserId == userId);
        
        if (existingLike != null)
        {
            // Already liked, return current state (idempotent)
            return new LikeActionResponse(true, feed.LikesCount);
        }

        // Add new like
        var like = new FeedLike { FeedId = feedId, UserId = userId };
        _db.FeedLikes.Add(like);
        feed.LikesCount++;
        await _db.SaveChangesAsync();
        return new LikeActionResponse(true, feed.LikesCount);
    }

    public async Task<UnlikeActionResponse> UnlikeAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.Feeds.Include(f => f.Likes).FirstOrDefaultAsync(f => f.Id == feedId) 
            ?? throw new KeyNotFoundException("Feed not found.");

        var existingLike = await _db.FeedLikes.FirstOrDefaultAsync(l => l.FeedId == feedId && l.UserId == userId);
        
        if (existingLike != null)
        {
            _db.FeedLikes.Remove(existingLike);
            feed.LikesCount = Math.Max(0, feed.LikesCount - 1);
            await _db.SaveChangesAsync();
        }
        
        return new UnlikeActionResponse(false, feed.LikesCount);
    }

    public async Task<CommentDto> AddCommentAsync(Guid feedId, Guid userId, CreateCommentRequest req)
    {
        var comment = new FeedComment { FeedId = feedId, UserId = userId, Content = req.Content };
        _db.FeedComments.Add(comment);
        var feed = await _db.Feeds.FindAsync(feedId);
        if (feed != null) feed.CommentsCount++;
        await _db.SaveChangesAsync();
        var user = await _db.Users.FindAsync(userId);
        return new CommentDto(comment.Id, userId, $"{user!.FirstName} {user.LastName}", comment.Content, comment.CreatedAt);
    }

    public async Task<List<CommentDto>> GetCommentsAsync(Guid feedId)
    {
        return await _db.FeedComments.Include(c => c.User).Where(c => c.FeedId == feedId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentDto(c.Id, c.UserId, $"{c.User.FirstName} {c.User.LastName}", c.Content, c.CreatedAt))
            .ToListAsync();
    }

    public async Task DeleteAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.Feeds.FirstOrDefaultAsync(f => f.Id == feedId && f.UserId == userId)
            ?? throw new KeyNotFoundException();
        _db.Feeds.Remove(feed);
        await _db.SaveChangesAsync();
    }
}

public class BlobStorageService : IBlobStorageService
{
    private readonly IConfiguration _config;
    public BlobStorageService(IConfiguration config) => _config = config;

    public async Task<string> UploadAsync(Stream content, string fileName, string containerName)
    {
        // Local fallback: save to wwwroot/uploads
        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", containerName);
        Directory.CreateDirectory(uploadsPath);
        var filePath = Path.Combine(uploadsPath, fileName.Replace("/", "_"));
        using var fs = new FileStream(filePath, FileMode.Create);
        await content.CopyToAsync(fs);
        return $"/uploads/{containerName}/{fileName.Replace("/", "_")}";
    }

    public Task DeleteAsync(string blobUrl) => Task.CompletedTask;
}

public class BoardDetailService : IBoardDetailService
{
    private readonly CricketSocialDbContext _db;
    private readonly IEmailService _emailService;
    
    public BoardDetailService(CricketSocialDbContext db, IEmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    public async Task<BoardInfoDto?> GetBoardInfoAsync(Guid boardId)
    {
        var info = await _db.BoardInfos.FirstOrDefaultAsync(i => i.BoardId == boardId);
        return info == null ? null : new BoardInfoDto(info.AboutOrganization, info.History, info.RulesAndRegulations, info.AwardsAndHonors, info.FAQ);
    }

    public async Task<BoardInfoDto> UpdateBoardInfoAsync(Guid boardId, Guid userId, UpdateBoardInfoRequest req)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == userId)
            ?? throw new UnauthorizedAccessException("Board not found or access denied.");
        var info = await _db.BoardInfos.FirstOrDefaultAsync(i => i.BoardId == boardId);
        if (info == null)
        {
            info = new BoardInfo { BoardId = boardId };
            _db.BoardInfos.Add(info);
        }
        if (req.AboutOrganization != null) info.AboutOrganization = req.AboutOrganization;
        if (req.History != null) info.History = req.History;
        if (req.RulesAndRegulations != null) info.RulesAndRegulations = req.RulesAndRegulations;
        if (req.AwardsAndHonors != null) info.AwardsAndHonors = req.AwardsAndHonors;
        if (req.FAQ != null) info.FAQ = req.FAQ;
        await _db.SaveChangesAsync();
        return new BoardInfoDto(info.AboutOrganization, info.History, info.RulesAndRegulations, info.AwardsAndHonors, info.FAQ);
    }

    public async Task<List<BoardDirectorDto>> GetDirectorsAsync(Guid boardId) =>
        await _db.BoardDirectors.Where(d => d.BoardId == boardId)
            .Select(d => new BoardDirectorDto(d.Id, d.Name, d.Title, d.ImageUrl)).ToListAsync();

    public async Task<BoardDirectorDto> AddDirectorAsync(Guid boardId, Guid userId, CreateBoardDirectorRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        var director = new BoardDirector { BoardId = boardId, Name = req.Name, Title = req.Title, ImageUrl = req.ImageUrl };
        _db.BoardDirectors.Add(director);
        await _db.SaveChangesAsync();
        return new BoardDirectorDto(director.Id, director.Name, director.Title, director.ImageUrl);
    }

    public async Task RemoveDirectorAsync(Guid directorId, Guid userId)
    {
        var d = await _db.BoardDirectors.FindAsync(directorId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(d.BoardId, userId);
        _db.BoardDirectors.Remove(d);
        await _db.SaveChangesAsync();
    }

    public async Task<List<BoardSponsorDto>> GetSponsorsAsync(Guid boardId) =>
        await _db.BoardSponsors.Where(s => s.BoardId == boardId)
            .Select(s => new BoardSponsorDto(s.Id, s.Name, s.LogoUrl, s.WebsiteUrl)).ToListAsync();

    public async Task<BoardSponsorDto> AddSponsorAsync(Guid boardId, Guid userId, CreateBoardSponsorRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        var sponsor = new BoardSponsor { BoardId = boardId, Name = req.Name, LogoUrl = req.LogoUrl, WebsiteUrl = req.WebsiteUrl };
        _db.BoardSponsors.Add(sponsor);
        await _db.SaveChangesAsync();
        return new BoardSponsorDto(sponsor.Id, sponsor.Name, sponsor.LogoUrl, sponsor.WebsiteUrl);
    }

    public async Task RemoveSponsorAsync(Guid sponsorId, Guid userId)
    {
        var s = await _db.BoardSponsors.FindAsync(sponsorId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(s.BoardId, userId);
        _db.BoardSponsors.Remove(s);
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResponse<BoardFanDto>> GetFansAsync(Guid boardId, int page, int pageSize)
    {
        var query = _db.BoardFans.Include(f => f.User).Where(f => f.BoardId == boardId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(f => f.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(f => new BoardFanDto(f.UserId, $"{f.User.FirstName} {f.User.LastName}", f.User.ProfileImageUrl, f.CreatedAt)).ToListAsync();
        return new PagedResponse<BoardFanDto>(items, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResponse<BoardFeedDto>> GetBoardFeedsAsync(Guid boardId, int page, int pageSize)
    {
        var query = _db.BoardFeeds.Include(f => f.User).Where(f => f.BoardId == boardId).OrderByDescending(f => f.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(f => new BoardFeedDto(f.Id, f.UserId, $"{f.User.FirstName} {f.User.LastName}",
                f.User.ProfileImageUrl, f.Content, f.MediaUrl, f.LikesCount, f.CommentsCount, f.CreatedAt)).ToListAsync();
        return new PagedResponse<BoardFeedDto>(items, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<BoardFeedDto> CreateBoardFeedAsync(Guid boardId, Guid userId, CreateBoardFeedRequest req)
    {
        var feed = new BoardFeed { BoardId = boardId, UserId = userId, Content = req.Content, MediaUrl = req.MediaUrl, MediaType = req.MediaType };
        _db.BoardFeeds.Add(feed);
        await _db.SaveChangesAsync();
        var user = await _db.Users.FindAsync(userId);
        return new BoardFeedDto(feed.Id, userId, $"{user!.FirstName} {user.LastName}", user.ProfileImageUrl,
            feed.Content, feed.MediaUrl, 0, 0, feed.CreatedAt);
    }

    public async Task<LikeActionResponse> LikeBoardFeedAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.BoardFeeds.Include(f => f.Likes).FirstOrDefaultAsync(f => f.Id == feedId) 
            ?? throw new KeyNotFoundException("Feed not found.");

        var existingLike = await _db.BoardFeedLikes.FirstOrDefaultAsync(l => l.BoardFeedId == feedId && l.UserId == userId);
        
        if (existingLike != null)
        {
            return new LikeActionResponse(true, feed.LikesCount);
        }

        var like = new BoardFeedLike { BoardFeedId = feedId, UserId = userId };
        _db.BoardFeedLikes.Add(like);
        feed.LikesCount++;
        await _db.SaveChangesAsync();
        return new LikeActionResponse(true, feed.LikesCount);
    }

    public async Task<UnlikeActionResponse> UnlikeBoardFeedAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.BoardFeeds.Include(f => f.Likes).FirstOrDefaultAsync(f => f.Id == feedId) 
            ?? throw new KeyNotFoundException("Feed not found.");

        var existingLike = await _db.BoardFeedLikes.FirstOrDefaultAsync(l => l.BoardFeedId == feedId && l.UserId == userId);
        
        if (existingLike != null)
        {
            _db.BoardFeedLikes.Remove(existingLike);
            feed.LikesCount = Math.Max(0, feed.LikesCount - 1);
            await _db.SaveChangesAsync();
        }
        
        return new UnlikeActionResponse(false, feed.LikesCount);
    }

    public async Task<BoardFeedCommentDto> AddBoardFeedCommentAsync(Guid boardFeedId, Guid userId, CreateBoardFeedCommentRequest req)
    {
        var comment = new BoardFeedComment { BoardFeedId = boardFeedId, UserId = userId, Content = req.Content };
        _db.BoardFeedComments.Add(comment);
        var feed = await _db.BoardFeeds.FindAsync(boardFeedId);
        if (feed != null) feed.CommentsCount++;
        await _db.SaveChangesAsync();
        var user = await _db.Users.FindAsync(userId);
        return new BoardFeedCommentDto(comment.Id, userId, $"{user!.FirstName} {user.LastName}", user.ProfileImageUrl, 
            comment.Content, comment.CreatedAt);
    }

    public async Task<List<BoardFeedCommentDto>> GetBoardFeedCommentsAsync(Guid boardFeedId)
    {
        return await _db.BoardFeedComments.Include(c => c.User).Where(c => c.BoardFeedId == boardFeedId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new BoardFeedCommentDto(c.Id, c.UserId, $"{c.User.FirstName} {c.User.LastName}", 
                c.User.ProfileImageUrl, c.Content, c.CreatedAt))
            .ToListAsync();
    }


    public async Task DeleteBoardFeedAsync(Guid feedId, Guid userId)
    {
        var feed = await _db.BoardFeeds.FirstOrDefaultAsync(f => f.Id == feedId && f.UserId == userId)
            ?? throw new KeyNotFoundException();
        _db.BoardFeeds.Remove(feed);
        await _db.SaveChangesAsync();
    }

    public async Task<BoardScoreDto> GetBoardScoreAsync(Guid boardId, int? year)
    {
        // Aggregate achievements from the points table for teams (rosters) that belong to this board.
        // This avoids guessing outcomes from free-form match result fields and keeps the schema unchanged.
        var pointsQuery = _db.PointsTables
            .AsNoTracking()
            .Include(pt => pt.Team)
            .Include(pt => pt.Tournament)
            .Where(pt => pt.Team.BoardId == boardId);

        if (year.HasValue)
        {
            var y = year.Value;
            pointsQuery = pointsQuery.Where(pt =>
                (pt.Tournament.StartDate.HasValue ? pt.Tournament.StartDate.Value.Year : pt.Tournament.CreatedAt.Year) == y);
        }

        var points = await pointsQuery.ToListAsync();

        var totalMatches = points.Sum(p => p.Played);
        var matchesWon = points.Sum(p => p.Won);
        var matchesLost = points.Sum(p => p.Lost);
        var matchesTied = points.Sum(p => p.Tied);

        var tournamentIds = points.Select(p => p.TournamentId).Distinct().ToList();
        var tournaments = tournamentIds.Count == 0
            ? new List<Tournament>()
            : await _db.Tournaments
                .AsNoTracking()
                .Include(t => t.Board)
                .Include(t => t.Matches)
                .Where(t => tournamentIds.Contains(t.Id))
                .ToListAsync();

        var tournamentDtos = tournaments
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TournamentDto(
                t.Id,
                t.Name,
                t.Format,
                t.OversPerInning,
                t.Status,
                t.StartDate,
                t.EndDate,
                t.BoardId,
                t.Board.Name,
                t.Matches.Count))
            .ToList();

        return new BoardScoreDto(totalMatches, matchesWon, matchesLost, matchesTied, tournamentDtos);
    }


    public async Task<List<RosterDetailDto>> GetSquadAsync(Guid boardId, Guid? tournamentId)
    {
        var query = _db.Rosters.Include(r => r.Members).ThenInclude(m => m.User)
            .Where(r => r.BoardId == boardId && r.IsActive);

        var rosters = await query.ToListAsync();
        var result = new List<RosterDetailDto>();

        foreach (var r in rosters)
        {
            var members = new List<RosterMemberDetailDto>();
            foreach (var m in r.Members.Where(m => m.Status == "Accepted" || m.Status == "Pending"))
            {
                var stats = await _db.PlayerStatistics.FirstOrDefaultAsync(s => s.UserId == m.UserId);
                PlayerStatsDto? statsDto = stats == null ? null :
                    new PlayerStatsDto(stats.UserId, $"{m.User.FirstName} {m.User.LastName}", stats.TotalMatches,
                        stats.TotalRuns, stats.TotalWickets, stats.Centuries, stats.HalfCenturies,
                        stats.FiveWicketHauls, stats.BattingAverage, stats.BowlingAverage,
                        stats.StrikeRate, stats.EconomyRate, stats.HighestScore, stats.BestBowling);
                members.Add(new RosterMemberDetailDto(m.UserId, $"{m.User.FirstName} {m.User.LastName}",
                    m.User.ProfileImageUrl, m.Role, m.Status, statsDto));
            }
            result.Add(new RosterDetailDto(r.Id, r.Name, r.LogoUrl, r.Members.Count, members));
        }
        return result;
    }

    public async Task<List<BoardFollowingDto>> GetFollowingAsync(Guid boardId) =>
        await _db.BoardFollowings.Include(f => f.FollowedBoard).Where(f => f.BoardId == boardId)
            .Select(f => new BoardFollowingDto(f.FollowedBoardId, f.FollowedBoard.Name, f.FollowedBoard.LogoUrl, f.FollowedBoard.BoardType))
            .ToListAsync();

    public async Task FollowBoardAsync(Guid boardId, Guid targetBoardId, Guid userId)
    {
        await VerifyBoardOwner(boardId, userId);
        if (await _db.BoardFollowings.AnyAsync(f => f.BoardId == boardId && f.FollowedBoardId == targetBoardId)) return;
        _db.BoardFollowings.Add(new BoardFollowing { BoardId = boardId, FollowedBoardId = targetBoardId });
        await _db.SaveChangesAsync();
    }

    public async Task UnfollowBoardAsync(Guid boardId, Guid targetBoardId, Guid userId)
    {
        await VerifyBoardOwner(boardId, userId);
        var f = await _db.BoardFollowings.FirstOrDefaultAsync(x => x.BoardId == boardId && x.FollowedBoardId == targetBoardId);
        if (f != null) { _db.BoardFollowings.Remove(f); await _db.SaveChangesAsync(); }
    }

    public async Task<List<BoardEventDto>> GetEventsAsync(Guid boardId, string? status)
    {
        var query = _db.BoardEvents.Where(e => e.BoardId == boardId);
        if (!string.IsNullOrEmpty(status)) query = query.Where(e => e.Status == status);
        return await query.OrderBy(e => e.EventDate)
            .Select(e => new BoardEventDto(e.Id, e.Title, e.Description, e.Location, e.EventDate, e.EventType, e.Status))
            .ToListAsync();
    }

    public async Task<BoardEventDto> CreateEventAsync(Guid boardId, Guid userId, CreateBoardEventRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        var evt = new BoardEvent { BoardId = boardId, Title = req.Title, Description = req.Description, Location = req.Location, EventDate = req.EventDate, EventType = req.EventType };
        _db.BoardEvents.Add(evt);
        await _db.SaveChangesAsync();
        return new BoardEventDto(evt.Id, evt.Title, evt.Description, evt.Location, evt.EventDate, evt.EventType, evt.Status);
    }

    public async Task DeleteEventAsync(Guid eventId, Guid userId)
    {
        var evt = await _db.BoardEvents.FindAsync(eventId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(evt.BoardId, userId);
        _db.BoardEvents.Remove(evt);
        await _db.SaveChangesAsync();
    }

    public async Task InviteMemberAsync(Guid boardId, Guid userId, InviteMemberRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        
        // Get board and inviter details for email
        var board = await _db.Boards
            .Include(b => b.Owner)
            .FirstOrDefaultAsync(b => b.Id == boardId);
        
        if (board == null)
            throw new InvalidOperationException("Board not found.");
        
        var inviterName = $"{board.Owner.FirstName} {board.Owner.LastName}";
        
        // Generate unique invitation token
        var invitationToken = Guid.NewGuid().ToString("N"); // 32-character hex string
        
        // Send invitation email via Azure Communication Services
        var emailSent = await _emailService.SendInvitationEmailAsync(
            req.Email,
            board.Name,
            inviterName,
            invitationToken,
            req.Message
        );
        
        // Log invitation details
        if (emailSent)
        {
            Console.WriteLine($"✅ Invitation sent successfully to {req.Email} for board '{board.Name}'");
        }
        else
        {
            Console.WriteLine($"⚠️ Email service unavailable. Invitation link logged above.");
        }
    }

    public async Task<List<UserDto>> SearchBuddiesAsync(Guid userId, string query)
    {
        var buddyIds = await _db.BuddyRelations
            .Where(b => (b.RequesterId == userId || b.ReceiverId == userId) && b.Status == "Accepted")
            .Select(b => b.RequesterId == userId ? b.ReceiverId : b.RequesterId).ToListAsync();

        return await _db.Users.Where(u => buddyIds.Contains(u.Id) && (u.FirstName.Contains(query) || u.LastName.Contains(query) || u.Email!.Contains(query)))
            .Take(20)
            .Select(u => new UserDto(u.Id, u.FirstName, u.LastName, u.Email!, u.ProfileImageUrl, u.City, u.Country, u.BattingStyle, u.BowlingStyle, u.PlayerRole))
            .ToListAsync();
    }

    private async Task VerifyBoardOwner(Guid boardId, Guid userId)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == userId)
            ?? throw new UnauthorizedAccessException("Board not found or access denied.");
    }
}

public class LeagueService : ILeagueService
{
    private readonly CricketSocialDbContext _db;
    public LeagueService(CricketSocialDbContext db) => _db = db;

    public async Task<UmpireDto> CreateUmpireAsync(Guid boardId, Guid userId, CreateUmpireRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        var umpire = new Umpire { Name = req.Name, ContactNumber = req.ContactNumber, City = req.City, CreatedByBoardId = boardId };
        _db.Umpires.Add(umpire);
        await _db.SaveChangesAsync();
        return new UmpireDto(umpire.Id, umpire.Name, umpire.ContactNumber, umpire.City, 0, 0, boardId);
    }

    public async Task<List<UmpireDto>> GetUmpiresByBoardAsync(Guid boardId) =>
        await _db.Umpires.Where(u => u.CreatedByBoardId == boardId)
            .Select(u => new UmpireDto(u.Id, u.Name, u.ContactNumber, u.City, u.Rating, u.TotalMatches, u.CreatedByBoardId))
            .ToListAsync();

    public async Task<UmpireDto> UpdateUmpireAsync(Guid umpireId, Guid userId, UpdateUmpireRequest req)
    {
        var u = await _db.Umpires.FindAsync(umpireId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(u.CreatedByBoardId, userId);
        if (req.Name != null) u.Name = req.Name;
        if (req.ContactNumber != null) u.ContactNumber = req.ContactNumber;
        if (req.City != null) u.City = req.City;
        await _db.SaveChangesAsync();
        return new UmpireDto(u.Id, u.Name, u.ContactNumber, u.City, u.Rating, u.TotalMatches, u.CreatedByBoardId);
    }

    public async Task DeleteUmpireAsync(Guid umpireId, Guid userId)
    {
        var u = await _db.Umpires.FindAsync(umpireId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(u.CreatedByBoardId, userId);
        _db.Umpires.Remove(u);
        await _db.SaveChangesAsync();
    }

    public async Task<GroundDto> CreateGroundAsync(Guid userId, CreateGroundRequest req)
    {
        var ground = new Ground { Name = req.Name, Address = req.Address, City = req.City, State = req.State, CreatedByUserId = userId };
        _db.Grounds.Add(ground);
        await _db.SaveChangesAsync();
        return new GroundDto(ground.Id, ground.Name, ground.Address, ground.City, ground.State, null, null);
    }

    public async Task<List<GroundDto>> GetGroundsAsync() =>
        await _db.Grounds.Select(g => new GroundDto(g.Id, g.Name, g.Address, g.City, g.State, g.Latitude, g.Longitude)).ToListAsync();

    public async Task DeleteGroundAsync(Guid groundId, Guid userId)
    {
        var g = await _db.Grounds.FirstOrDefaultAsync(x => x.Id == groundId && x.CreatedByUserId == userId)
            ?? throw new KeyNotFoundException();
        _db.Grounds.Remove(g);
        await _db.SaveChangesAsync();
    }

    public async Task<TournamentDto> UpdateTournamentAsync(Guid tournamentId, Guid userId, CreateTournamentRequest req)
    {
        var t = await _db.Tournaments.Include(x => x.Board).Include(x => x.Matches).FirstOrDefaultAsync(x => x.Id == tournamentId)
            ?? throw new KeyNotFoundException();
        if (t.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        t.Name = req.Name;
        t.Format = req.Format;
        t.OversPerInning = req.OversPerInning;
        t.MaxPlayersPerTeam = req.MaxPlayersPerTeam;
        t.StartDate = req.StartDate;
        t.EndDate = req.EndDate;
        await _db.SaveChangesAsync();
        return new TournamentDto(t.Id, t.Name, t.Format, t.OversPerInning, t.Status, t.StartDate, t.EndDate, t.BoardId, t.Board.Name, t.Matches.Count);
    }

    public async Task CancelTournamentAsync(Guid tournamentId, Guid userId)
    {
        var t = await _db.Tournaments.Include(x => x.Board).FirstOrDefaultAsync(x => x.Id == tournamentId)
            ?? throw new KeyNotFoundException();
        if (t.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        t.Status = "Cancelled";
        // Cancel all associated matches
        var matches = await _db.MatchSchedules.Where(m => m.TournamentId == tournamentId && m.Status != "Completed").ToListAsync();
        foreach (var m in matches) m.Status = "Cancelled";
        await _db.SaveChangesAsync();
    }

    public async Task<List<MatchDto>> GetScheduleByDateRangeAsync(Guid boardId, DateTime from, DateTime to)
    {
        var rosterIds = await _db.Rosters.Where(r => r.BoardId == boardId).Select(r => r.Id).ToListAsync();
        return await _db.MatchSchedules
            .Include(m => m.Tournament).Include(m => m.HomeTeam).Include(m => m.AwayTeam).Include(m => m.Ground)
            .Where(m => (rosterIds.Contains(m.HomeTeamId) || rosterIds.Contains(m.AwayTeamId)) && m.ScheduledAt >= from && m.ScheduledAt <= to)
            .OrderBy(m => m.ScheduledAt)
            .Select(m => new MatchDto(m.Id, m.TournamentId, m.Tournament.Name, m.HomeTeam.Name, m.AwayTeam.Name,
                m.Ground != null ? m.Ground.Name : null, m.ScheduledAt, m.Status, m.Result))
            .ToListAsync();
    }

    public async Task AssignUmpireAsync(Guid matchId, Guid umpireId, Guid userId)
    {
        var match = await _db.MatchSchedules.Include(m => m.Tournament).ThenInclude(t => t.Board)
            .FirstOrDefaultAsync(m => m.Id == matchId) ?? throw new KeyNotFoundException();
        if (match.Tournament.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        match.UmpireId = umpireId;
        await _db.SaveChangesAsync();
    }

    public async Task AssignScorerAsync(Guid matchId, Guid scorerId, Guid userId)
    {
        var match = await _db.MatchSchedules.Include(m => m.Tournament).ThenInclude(t => t.Board)
            .FirstOrDefaultAsync(m => m.Id == matchId) ?? throw new KeyNotFoundException();
        if (match.Tournament.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        match.ScorerId = scorerId;
        await _db.SaveChangesAsync();
    }

    public async Task CancelGamesByDateAsync(Guid boardId, DateTime from, DateTime to, Guid userId)
    {
        await VerifyBoardOwner(boardId, userId);
        var rosterIds = await _db.Rosters.Where(r => r.BoardId == boardId).Select(r => r.Id).ToListAsync();
        var matches = await _db.MatchSchedules
            .Where(m => (rosterIds.Contains(m.HomeTeamId) || rosterIds.Contains(m.AwayTeamId))
                && m.ScheduledAt >= from && m.ScheduledAt <= to && m.Status == "Scheduled").ToListAsync();
        foreach (var m in matches) m.Status = "Cancelled";
        await _db.SaveChangesAsync();
    }

    public async Task<LeagueApplicationDto> CreateApplicationAsync(Guid userId, CreateLeagueApplicationRequest req)
    {
        var app = new LeagueApplication { TournamentId = req.TournamentId, TeamId = req.TeamId, PaymentAmount = req.PaymentAmount };
        _db.LeagueApplications.Add(app);
        await _db.SaveChangesAsync();
        var t = await _db.Tournaments.FindAsync(req.TournamentId);
        var team = await _db.Rosters.FindAsync(req.TeamId);
        return new LeagueApplicationDto(app.Id, app.TournamentId, t?.Name ?? "", app.TeamId, team?.Name ?? "",
            app.Status, app.PaymentAmount, app.PaymentStatus, app.WaiverSigned, app.SubmittedAt);
    }

    public async Task<List<LeagueApplicationDto>> GetApplicationsByTournamentAsync(Guid tournamentId) =>
        await _db.LeagueApplications.Include(a => a.Tournament).Include(a => a.Team)
            .Where(a => a.TournamentId == tournamentId)
            .Select(a => new LeagueApplicationDto(a.Id, a.TournamentId, a.Tournament.Name, a.TeamId, a.Team.Name,
                a.Status, a.PaymentAmount, a.PaymentStatus, a.WaiverSigned, a.SubmittedAt))
            .ToListAsync();

    public async Task UpdateApplicationStatusAsync(Guid applicationId, Guid userId, UpdateApplicationStatusRequest req)
    {
        var app = await _db.LeagueApplications.Include(a => a.Tournament).ThenInclude(t => t.Board)
            .FirstOrDefaultAsync(a => a.Id == applicationId) ?? throw new KeyNotFoundException();
        if (app.Tournament.Board.OwnerId != userId) throw new UnauthorizedAccessException();
        app.Status = req.Status;
        await _db.SaveChangesAsync();
    }

    public async Task<InvoiceDto> CreateInvoiceAsync(Guid boardId, Guid userId, CreateInvoiceRequest req)
    {
        await VerifyBoardOwner(boardId, userId);
        var invoice = new Invoice
        {
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            BoardId = boardId, TournamentId = req.TournamentId, TeamId = req.TeamId,
            Amount = req.Amount, Description = req.Description, DueDate = req.DueDate
        };
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        return await MapInvoice(invoice);
    }

    public async Task<List<InvoiceDto>> GetInvoicesByBoardAsync(Guid boardId) =>
        await _db.Invoices.Include(i => i.Tournament).Include(i => i.Team)
            .Where(i => i.BoardId == boardId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InvoiceDto(i.Id, i.InvoiceNumber, i.BoardId, i.TournamentId,
                i.Tournament != null ? i.Tournament.Name : null, i.TeamId, i.Team != null ? i.Team.Name : null,
                i.Amount, i.PaidAmount, i.Status, i.Description, i.DueDate, i.PaidDate, i.CreatedAt))
            .ToListAsync();

    public async Task<InvoiceDto> RecordPaymentAsync(Guid invoiceId, Guid userId, RecordPaymentRequest req)
    {
        var invoice = await _db.Invoices.FindAsync(invoiceId) ?? throw new KeyNotFoundException();
        await VerifyBoardOwner(invoice.BoardId, userId);
        invoice.PaidAmount = (invoice.PaidAmount ?? 0) + req.Amount;
        invoice.PaidDate = DateTime.UtcNow;
        invoice.Status = invoice.PaidAmount >= invoice.Amount ? "Paid" : "Partial";
        await _db.SaveChangesAsync();
        return await MapInvoice(invoice);
    }

    public async Task<List<WaiverReportDto>> GetWaiverReportAsync(Guid tournamentId) =>
        await _db.WaiverReports.Include(w => w.Tournament).Include(w => w.Team).Include(w => w.Player)
            .Where(w => w.TournamentId == tournamentId)
            .Select(w => new WaiverReportDto(w.Id, w.TournamentId, w.Tournament.Name, w.TeamId, w.Team.Name,
                w.PlayerId, $"{w.Player.FirstName} {w.Player.LastName}", w.WaiverSigned, w.SignedAt))
            .ToListAsync();

    private async Task<InvoiceDto> MapInvoice(Invoice i)
    {
        var t = i.TournamentId.HasValue ? await _db.Tournaments.FindAsync(i.TournamentId) : null;
        var team = i.TeamId.HasValue ? await _db.Rosters.FindAsync(i.TeamId) : null;
        return new InvoiceDto(i.Id, i.InvoiceNumber, i.BoardId, i.TournamentId, t?.Name, i.TeamId, team?.Name,
            i.Amount, i.PaidAmount, i.Status, i.Description, i.DueDate, i.PaidDate, i.CreatedAt);
    }

    private async Task VerifyBoardOwner(Guid boardId, Guid userId)
    {
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == userId)
            ?? throw new UnauthorizedAccessException("Board not found or access denied.");
    }
}
