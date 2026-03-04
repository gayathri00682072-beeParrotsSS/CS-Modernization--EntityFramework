using CricketSocial.API.Models.DTOs;

namespace CricketSocial.API.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task ForgotPasswordAsync(ForgotPasswordRequest request);
    Task ResetPasswordAsync(ResetPasswordRequest request);
    Task<bool> VerifyOtpAsync(VerifyOtpRequest request);
    Task SendPhoneOtpAsync(SendPhoneOtpRequest request);
    Task<bool> VerifyPhoneOtpAsync(VerifyPhoneOtpRequest request);
}

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
    Task<PlayerStatsDto?> GetPlayerStatsAsync(Guid userId);
    Task<PagedResponse<PlayerStatsDto>> GetTopBatsmenAsync(int page, int pageSize);
    Task<PagedResponse<PlayerStatsDto>> GetTopBowlersAsync(int page, int pageSize);
    Task<List<PlayerStatsDto>> ComparePlayersAsync(Guid userId1, Guid userId2);
    Task<string> UploadProfileImageAsync(Guid userId, Stream imageStream, string fileName);
}

public interface IBoardService
{
    Task<BoardDto> CreateAsync(Guid ownerId, CreateBoardRequest request);
    Task<BoardDto?> GetByIdAsync(Guid id);
    Task<PagedResponse<BoardDto>> GetByOwnerAsync(Guid ownerId, int page, int pageSize);
    Task<PagedResponse<BoardDto>> SearchAsync(string? query, string? boardType, int page, int pageSize);
    Task<BoardDto> UpdateAsync(Guid boardId, Guid ownerId, UpdateBoardRequest request);
    Task DeleteAsync(Guid boardId, Guid ownerId);
    Task AddFanAsync(Guid boardId, Guid userId);
    Task RemoveFanAsync(Guid boardId, Guid userId);
}

public interface IRosterService
{
    Task<RosterDto> CreateAsync(Guid userId, CreateRosterRequest request);
    Task<RosterDto?> GetByIdAsync(Guid id);
    Task<List<RosterDto>> GetByBoardAsync(Guid boardId);
    Task<RosterMemberDto> AddMemberAsync(Guid rosterId, AddRosterMemberRequest request);
    Task UpdateMemberStatusAsync(Guid memberId, string status);
    Task RemoveMemberAsync(Guid rosterId, Guid userId);
    Task DeleteAsync(Guid rosterId, Guid userId);
}

public interface ITournamentService
{
    Task<TournamentDto> CreateAsync(Guid userId, CreateTournamentRequest request);
    Task<TournamentDto?> GetByIdAsync(Guid id);
    Task<PagedResponse<TournamentDto>> GetByBoardAsync(Guid boardId, int page, int pageSize);
    Task<PagedResponse<TournamentDto>> GetUpcomingAsync(int page, int pageSize);
    Task<MatchDto> CreateMatchAsync(Guid userId, CreateMatchRequest request);
    Task<List<MatchDto>> GetMatchesByTournamentAsync(Guid tournamentId);
    Task CancelMatchAsync(Guid matchId, Guid userId);
}

public interface IScoringService
{
    Task<ScorecardDto?> GetScorecardAsync(Guid matchId);
    Task<ScorecardDto> CreateScorecardAsync(Guid matchId, string tossWonBy, string tossDecision);
    Task<ScorecardDto> CreateInningsAsync(Guid scorecardId, CreateInningsRequest request);
    Task<LiveScoreDto> RecordBallAsync(BallUpdateDto ball);
    Task LockScorecardAsync(Guid scorecardId);
    Task<ScorecardUnlockResponse> UnlockScorecardAsync(Guid scorecardId, UnlockScorecardRequest request);
}

public interface IFeedService
{
    Task<FeedDto> CreateAsync(Guid userId, CreateFeedRequest request);
    Task<PagedResponse<FeedDto>> GetFeedAsync(Guid userId, int page, int pageSize);
    Task<LikeActionResponse> LikeAsync(Guid feedId, Guid userId);
    Task<UnlikeActionResponse> UnlikeAsync(Guid feedId, Guid userId);
    Task<CommentDto> AddCommentAsync(Guid feedId, Guid userId, CreateCommentRequest request);
    Task<List<CommentDto>> GetCommentsAsync(Guid feedId);
    Task DeleteAsync(Guid feedId, Guid userId);
}

public interface IBlobStorageService
{
    Task<string> UploadAsync(Stream content, string fileName, string containerName);
    Task DeleteAsync(string blobUrl);
}

public interface IBoardDetailService
{
    // Board Info
    Task<BoardInfoDto?> GetBoardInfoAsync(Guid boardId);
    Task<BoardInfoDto> UpdateBoardInfoAsync(Guid boardId, Guid userId, UpdateBoardInfoRequest request);

    // Directors
    Task<List<BoardDirectorDto>> GetDirectorsAsync(Guid boardId);
    Task<BoardDirectorDto> AddDirectorAsync(Guid boardId, Guid userId, CreateBoardDirectorRequest request);
    Task RemoveDirectorAsync(Guid directorId, Guid userId);

    // Sponsors
    Task<List<BoardSponsorDto>> GetSponsorsAsync(Guid boardId);
    Task<BoardSponsorDto> AddSponsorAsync(Guid boardId, Guid userId, CreateBoardSponsorRequest request);
    Task RemoveSponsorAsync(Guid sponsorId, Guid userId);

    // Fans
    Task<PagedResponse<BoardFanDto>> GetFansAsync(Guid boardId, int page, int pageSize);

    // Pitch (Board Feed)
    Task<PagedResponse<BoardFeedDto>> GetBoardFeedsAsync(Guid boardId, int page, int pageSize);
    Task<BoardFeedDto> CreateBoardFeedAsync(Guid boardId, Guid userId, CreateBoardFeedRequest request);
    Task<LikeActionResponse> LikeBoardFeedAsync(Guid feedId, Guid userId);
    Task<UnlikeActionResponse> UnlikeBoardFeedAsync(Guid feedId, Guid userId);
    Task<BoardFeedCommentDto> AddBoardFeedCommentAsync(Guid boardFeedId, Guid userId, CreateBoardFeedCommentRequest request);
    Task<List<BoardFeedCommentDto>> GetBoardFeedCommentsAsync(Guid boardFeedId);
    Task DeleteBoardFeedAsync(Guid feedId, Guid userId);

    // Score
    Task<BoardScoreDto> GetBoardScoreAsync(Guid boardId, int? year);

    // Squad (Roster Detail)
    Task<List<RosterDetailDto>> GetSquadAsync(Guid boardId, Guid? tournamentId);

    // Fan-Of (Boards this board follows)
    Task<List<BoardFollowingDto>> GetFollowingAsync(Guid boardId);
    Task FollowBoardAsync(Guid boardId, Guid targetBoardId, Guid userId);
    Task UnfollowBoardAsync(Guid boardId, Guid targetBoardId, Guid userId);

    // Events
    Task<List<BoardEventDto>> GetEventsAsync(Guid boardId, string? status);
    Task<BoardEventDto> CreateEventAsync(Guid boardId, Guid userId, CreateBoardEventRequest request);
    Task DeleteEventAsync(Guid eventId, Guid userId);

    // Invite
    Task InviteMemberAsync(Guid boardId, Guid userId, InviteMemberRequest request);
    Task<List<UserDto>> SearchBuddiesAsync(Guid userId, string query);
}

public interface ILeagueService
{
    // Umpires
    Task<UmpireDto> CreateUmpireAsync(Guid boardId, Guid userId, CreateUmpireRequest request);
    Task<List<UmpireDto>> GetUmpiresByBoardAsync(Guid boardId);
    Task<UmpireDto> UpdateUmpireAsync(Guid umpireId, Guid userId, UpdateUmpireRequest request);
    Task DeleteUmpireAsync(Guid umpireId, Guid userId);

    // Grounds
    Task<GroundDto> CreateGroundAsync(Guid userId, CreateGroundRequest request);
    Task<List<GroundDto>> GetGroundsAsync();
    Task DeleteGroundAsync(Guid groundId, Guid userId);

    // Tournament Management
    Task<TournamentDto> UpdateTournamentAsync(Guid tournamentId, Guid userId, CreateTournamentRequest request);
    Task CancelTournamentAsync(Guid tournamentId, Guid userId);

    // Schedule Management
    Task<List<MatchDto>> GetScheduleByDateRangeAsync(Guid boardId, DateTime from, DateTime to);
    Task AssignUmpireAsync(Guid matchId, Guid umpireId, Guid userId);
    Task AssignScorerAsync(Guid matchId, Guid scorerId, Guid userId);
    Task CancelGamesByDateAsync(Guid boardId, DateTime from, DateTime to, Guid userId);

    // Applications
    Task<LeagueApplicationDto> CreateApplicationAsync(Guid userId, CreateLeagueApplicationRequest request);
    Task<List<LeagueApplicationDto>> GetApplicationsByTournamentAsync(Guid tournamentId);
    Task UpdateApplicationStatusAsync(Guid applicationId, Guid userId, UpdateApplicationStatusRequest request);

    // Invoicing
    Task<InvoiceDto> CreateInvoiceAsync(Guid boardId, Guid userId, CreateInvoiceRequest request);
    Task<List<InvoiceDto>> GetInvoicesByBoardAsync(Guid boardId);
    Task<InvoiceDto> RecordPaymentAsync(Guid invoiceId, Guid userId, RecordPaymentRequest request);

    // Waiver Report
    Task<List<WaiverReportDto>> GetWaiverReportAsync(Guid tournamentId);
}
