namespace CricketSocial.API.Models.DTOs;

// ── Auth ──
public record RegisterRequest(string FirstName, string LastName, string Email, string? PhoneNumber, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string RefreshToken, DateTime ExpiresAt, UserDto User);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Code, string NewPassword);
public record VerifyOtpRequest(string Email, string Otp);
public record SendPhoneOtpRequest(string PhoneNumber);
public record VerifyPhoneOtpRequest(string PhoneNumber, string Otp);

// ── User ──
public record UserDto(Guid Id, string FirstName, string LastName, string Email, string? ProfileImageUrl,
    string? City, string? Country, string? BattingStyle, string? BowlingStyle, string? PlayerRole);
public record UpdateProfileRequest(string? FirstName, string? LastName, string? City, string? State,
    string? Country, string? ZipCode, string? BattingStyle, string? BowlingStyle, string? PlayerRole);
public record PlayerStatsDto(Guid UserId, string PlayerName, int TotalMatches, int TotalRuns, int TotalWickets,
    int Centuries, int HalfCenturies, int FiveWicketHauls, double? BattingAverage, double? BowlingAverage,
    double? StrikeRate, double? EconomyRate, int HighestScore, string? BestBowling);

// ── Board ──
public record CreateBoardRequest(string Name, string BoardType, string? Description, string? City, string? State, string? Country);
public record BoardDto(Guid Id, string Name, string BoardType, string? Description, string? LogoUrl,
    string? City, string? Country, Guid OwnerId, string OwnerName, int FanCount, int RosterCount);
public record UpdateBoardRequest(string? Name, string? Description, string? City, string? State, string? Country);

// ── Roster ──
public record CreateRosterRequest(string Name, Guid BoardId);
public record RosterDto(Guid Id, string Name, Guid BoardId, string BoardName, string? LogoUrl, int MemberCount);
public record AddRosterMemberRequest(Guid UserId, string Role);
public record RosterMemberDto(Guid Id, Guid UserId, string UserName, string? ProfileImageUrl, string Role, string Status);

// ── Tournament ──
public record CreateTournamentRequest(string Name, Guid BoardId, string? Format, int? OversPerInning,
    int? MaxPlayersPerTeam, DateTime? StartDate, DateTime? EndDate);
public record TournamentDto(Guid Id, string Name, string? Format, int? OversPerInning, string Status,
    DateTime? StartDate, DateTime? EndDate, Guid BoardId, string BoardName, int MatchCount);

// ── Match Schedule ──
public record CreateMatchRequest(Guid TournamentId, Guid HomeTeamId, Guid AwayTeamId,
    Guid? GroundId, Guid? UmpireId, Guid? ScorerId, DateTime ScheduledAt);
public record MatchDto(Guid Id, Guid TournamentId, string TournamentName, string HomeTeamName,
    string AwayTeamName, string? GroundName, DateTime ScheduledAt, string Status, string? Result);

// ── Scorecard ──
public record ScorecardDto(Guid Id, Guid MatchId, string? TossWonBy, string? TossDecision,
    bool IsLocked, string Status, List<InningsDto> Innings);
public record InningsDto(Guid Id, int InningsNumber, string BattingTeamName, int TotalRuns,
    int TotalWickets, double TotalOvers, int Extras,
    List<BattingEntryDto> Batting, List<BowlingEntryDto> Bowling);
public record BattingEntryDto(Guid BatsmanId, string BatsmanName, int RunsScored, int BallsFaced,
    int Fours, int Sixes, string? DismissalType, string? BowlerName, int BattingPosition);
public record BowlingEntryDto(Guid BowlerId, string BowlerName, double Overs, int Maidens,
    int RunsConceded, int Wickets, int Wides, int NoBalls);

// ── Live Scoring (SignalR) ──
public record BallUpdateDto(Guid MatchId, int OverNumber, int BallNumber, Guid BatsmanId,
    Guid BowlerId, int Runs, string? ExtraType, int ExtraRuns, bool IsWicket, string? WicketType, string? Commentary);
public record LiveScoreDto(Guid MatchId, string BattingTeam, string BowlingTeam, int TotalRuns,
    int TotalWickets, double CurrentOver, string CurrentBatsman, string CurrentBowler, string LastSixBalls);

// ── Feed / Social ──
public record CreateFeedRequest(string? Content, string? MediaUrl, string? MediaType);
public record FeedDto(Guid Id, Guid UserId, string UserName, string? UserProfileImage,
    string? Content, string? MediaUrl, int LikesCount, int CommentsCount, DateTime CreatedAt);
public record CreateCommentRequest(string Content);
public record CommentDto(Guid Id, Guid UserId, string UserName, string Content, DateTime CreatedAt);

// ── Buddy ──
public record BuddyRequestDto(Guid Id, Guid RequesterId, string RequesterName, string? ProfileImage, string Status, DateTime CreatedAt);

// ── Pagination ──
public record PagedResponse<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);

// ── Board Info / Team Board ──
public record BoardInfoDto(string? AboutOrganization, string? History, string? RulesAndRegulations, string? AwardsAndHonors, string? FAQ);
public record UpdateBoardInfoRequest(string? AboutOrganization, string? History, string? RulesAndRegulations, string? AwardsAndHonors, string? FAQ);
public record BoardDirectorDto(Guid Id, string Name, string? Title, string? ImageUrl);
public record CreateBoardDirectorRequest(string Name, string? Title, string? ImageUrl);
public record BoardSponsorDto(Guid Id, string Name, string? LogoUrl, string? WebsiteUrl);
public record CreateBoardSponsorRequest(string Name, string? LogoUrl, string? WebsiteUrl);
public record BoardFanDto(Guid UserId, string UserName, string? ProfileImageUrl, DateTime JoinedAt);
public record BoardEventDto(Guid Id, string Title, string? Description, string? Location, DateTime EventDate, string EventType, string Status);
public record CreateBoardEventRequest(string Title, string? Description, string? Location, DateTime EventDate, string EventType);
public record BoardFeedDto(Guid Id, Guid UserId, string UserName, string? UserProfileImage, string? Content, string? MediaUrl, int LikesCount, int CommentsCount, DateTime CreatedAt);
public record CreateBoardFeedRequest(string? Content, string? MediaUrl, string? MediaType);
public record BoardFollowingDto(Guid BoardId, string BoardName, string? LogoUrl, string? BoardType);
public record InviteMemberRequest(string Email, string? Message);

// ── Board Score / Achievements ──
public record BoardScoreDto(int TotalMatches, int MatchesWon, int MatchesLost, int MatchesTied, List<TournamentDto> Tournaments);

// ── Roster Detail (for Squad tab) ──
public record RosterDetailDto(Guid Id, string Name, string? LogoUrl, int MemberCount, List<RosterMemberDetailDto> Members);
public record RosterMemberDetailDto(Guid UserId, string UserName, string? ProfileImageUrl, string Role, string Status, PlayerStatsDto? Stats);

// ── Umpire ──
public record UmpireDto(Guid Id, string Name, string? ContactNumber, string? City, double Rating, int TotalMatches, Guid CreatedByBoardId);
public record CreateUmpireRequest(string Name, string? Email, string? ContactNumber, string? City);
public record UpdateUmpireRequest(string? Name, string? ContactNumber, string? City);

// ── Ground ──
public record GroundDto(Guid Id, string Name, string? Address, string? City, string? State, double? Latitude, double? Longitude);
public record CreateGroundRequest(string Name, string? Address, string? City, string? State);

// ── League Application ──
public record LeagueApplicationDto(Guid Id, Guid TournamentId, string TournamentName, Guid TeamId, string TeamName,
    string Status, decimal? PaymentAmount, string? PaymentStatus, bool WaiverSigned, DateTime SubmittedAt);
public record CreateLeagueApplicationRequest(Guid TournamentId, Guid TeamId, decimal? PaymentAmount);
public record UpdateApplicationStatusRequest(string Status);

// ── Invoice ──
public record InvoiceDto(Guid Id, string InvoiceNumber, Guid BoardId, Guid? TournamentId, string? TournamentName,
    Guid? TeamId, string? TeamName, decimal Amount, decimal? PaidAmount, string Status,
    string? Description, DateTime DueDate, DateTime? PaidDate, DateTime CreatedAt);
public record CreateInvoiceRequest(Guid? TournamentId, Guid? TeamId, decimal Amount, string? Description, DateTime DueDate);
public record RecordPaymentRequest(decimal Amount);

// ── Waiver Report ──
public record WaiverReportDto(Guid Id, Guid TournamentId, string TournamentName, Guid TeamId, string TeamName,
    Guid PlayerId, string PlayerName, bool WaiverSigned, DateTime? SignedAt);

// ── Schedule Upload ──
public record ScheduleBulkUploadResult(int SuccessCount, int FailCount, List<string> Errors);
// ── Like/Unlike Actions (Idempotent) ──
public record LikeActionResponse(bool IsLiked, int LikesCount);
public record UnlikeActionResponse(bool IsLiked, int LikesCount);

// ── Scoring - Innings Management ──
public record CreateInningsRequest(int InningsNumber, Guid BattingTeamId, Guid BowlingTeamId);
public record UpdateInningsRequest(int? TotalRuns, int? TotalWickets, double? TotalOvers, int? Extras);
public record BattingOrderDto(int Position, Guid BatsmanId, string BatsmanName, bool IsOut, string? DismissalType);
public record CreateBattingOrderRequest(int Position, Guid BatsmanId);

// ── Unlock Scorecard with Verification ──
public record UnlockScorecardRequest(string VerificationCode);
public record ScorecardUnlockResponse(bool IsUnlocked, string Message);

// ── Board Pitch Feed Comments ──
public record CreateBoardFeedCommentRequest(string Content);
public record BoardFeedCommentDto(Guid Id, Guid UserId, string UserName, string? UserProfileImage, string Content, DateTime CreatedAt);