# CricketSocial — Modern Solution Architecture

---

## 1. HIGH-LEVEL SYSTEM ARCHITECTURE

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                            CLIENTS / CONSUMERS                              │
├─────────────────┬──────────────────────┬────────────────────────────────────┤
│   Web Browser   │   Mobile App (iOS)   │   Mobile App (Android)             │
│   React 18 SPA  │   (Future)           │   (Future)                         │
└────────┬────────┴──────────┬───────────┴──────────┬─────────────────────────┘
         │ HTTPS/WSS         │ HTTPS/WSS            │ HTTPS/WSS
         ▼                   ▼                      ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                        AZURE CLOUD PLATFORM                                 │
│                                                                             │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                    Azure Front Door / CDN                           │    │
│  │              (SSL Termination, Caching, WAF)                        │    │
│  └──────────────────────────┬──────────────────────────────────────────┘    │
│                             │                                               │
│  ┌──────────────────────────▼──────────────────────────────────────────┐    │
│  │              Azure App Service / Container Apps                     │    │
│  │                                                                     │    │
│  │  ┌───────────────────────────────────────────────────────────┐      │    │
│  │  │           ASP.NET Core 10 Web API                         │      │    │
│  │  │                                                           │      │    │
│  │  │   ┌──────────┐  ┌──────────┐  ┌────────────────────┐      │      │    │
│  │  │   │ REST API │  │ SignalR  │  │  Swagger/OpenAPI   │      │      │    │
│  │  │   │ (JSON)   │  │ Hub(WSS) │  │  Documentation     │      │      │    │
│  │  │   └──────────┘  └──────────┘  └────────────────────┘      │      │    │
│  │  └───────────────────────────────────────────────────────────┘      │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│                             │                                               │
│  ┌──────────────────────────▼──────────────────────────────────────────┐    │
│  │                    Azure Database for MySQL                         │    │
│  │                    (29 Tables, EF Core ORM)                         │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│                                                                             │
│  ┌─────────────────┐  ┌──────────────────┐  ┌─────────────────────────┐     │
│  │  Azure Blob     │  │ Azure Key Vault  │  │ Azure Monitor /         │     │
│  │  Storage (Media)│  │ (Secrets, Keys)  │  │ Application Insights    │     │
│  └─────────────────┘  └──────────────────┘  └─────────────────────────┘     │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 2. APPLICATION ARCHITECTURE (LAYERED)

```
┌─────────────────────────────────────────────────────────────────┐
│                     PRESENTATION LAYER                          │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐  │
│  │              React 18 + TypeScript + Vite                  │  │
│  │                                                            │  │
│  │  Pages:                                                    │  │
│  │  ┌──────────┐ ┌──────────┐ ┌───────────┐ ┌────────────┐   │  │
│  │  │ Landing  │ │  Login   │ │ Register  │ │  Profile   │   │  │
│  │  │  Page    │ │  Page    │ │   Page    │ │   Page     │   │  │
│  │  └──────────┘ └──────────┘ └───────────┘ └────────────┘   │  │
│  │  ┌──────────┐ ┌──────────┐ ┌───────────┐ ┌────────────┐   │  │
│  │  │Dashboard │ │  Board   │ │   Feed    │ │   Live     │   │  │
│  │  │  Page    │ │  Detail  │ │   Page    │ │  Scoring   │   │  │
│  │  └──────────┘ └──────────┘ └───────────┘ └────────────┘   │  │
│  │                                                            │  │
│  │  State:  Zustand (Auth)  │  React Query (Server State)    │  │
│  │  HTTP:   Axios           │  WebSocket: @microsoft/signalr │  │
│  │  Style:  Tailwind CSS    │  Routing:   React Router v6    │  │
│  └────────────────────────────────────────────────────────────┘  │
│                          │  HTTP/REST  │  WSS/SignalR             │
├──────────────────────────▼─────────────▼─────────────────────────┤
│                       API LAYER                                  │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐  │
│  │              ASP.NET Core 10 Web API                       │  │
│  │                                                            │  │
│  │  Middleware Pipeline:                                      │  │
│  │  ┌──────┐ ┌──────┐ ┌────────┐ ┌───────┐ ┌─────────────┐  │  │
│  │  │ CORS │→│ Auth │→│ Error  │→│Routing│→│  Controller  │  │  │
│  │  │      │ │ JWT  │ │Handler │ │       │ │  Endpoints   │  │  │
│  │  └──────┘ └──────┘ └────────┘ └───────┘ └─────────────┘  │  │
│  │                                                            │  │
│  │  Controllers (7):              SignalR Hub (1):            │  │
│  │  ┌─────────────────────┐      ┌─────────────────────┐     │  │
│  │  │ AuthController      │      │ ScoringHub           │     │  │
│  │  │ UsersController     │      │  • JoinMatch()       │     │  │
│  │  │ BoardsController    │      │  • LeaveMatch()      │     │  │
│  │  │ RostersController   │      │  • RecordBall()      │     │  │
│  │  │ TournamentsController│     │  • WicketFallen()    │     │  │
│  │  │ ScoringController   │      │  • InningsBreak()    │     │  │
│  │  │ FeedsController     │      └─────────────────────┘     │  │
│  │  └─────────────────────┘                                   │  │
│  │                                                            │  │
│  │  Route Pattern: /api/v1/{controller}/{action}              │  │
│  └────────────────────────────────────────────────────────────┘  │
│                              │                                   │
├──────────────────────────────▼───────────────────────────────────┤
│                     SERVICE LAYER                                │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐  │
│  │  Business Logic Services (DI-injected)                     │  │
│  │                                                            │  │
│  │  ┌─────────────┐ ┌─────────────┐ ┌──────────────────┐     │  │
│  │  │ IAuthService│ │ IUserService│ │ IBoardService    │     │  │
│  │  │  • Register │ │  • Profile  │ │  • CRUD          │     │  │
│  │  │  • Login    │ │  • Stats    │ │  • Fans          │     │  │
│  │  │  • JWT Gen  │ │  • Compare  │ │  • Search        │     │  │
│  │  │  • OTP      │ │  • Rankings │ │  • Directors     │     │  │
│  │  └─────────────┘ └─────────────┘ └──────────────────┘     │  │
│  │  ┌─────────────┐ ┌──────────────┐ ┌─────────────────┐     │  │
│  │  │IRosterSvc   │ │ITournamentSvc│ │ IScoringService │     │  │
│  │  │  • CRUD     │ │  • CRUD      │ │  • Scorecards   │     │  │
│  │  │  • Members  │ │  • Matches   │ │  • Ball-by-Ball │     │  │
│  │  │  • Status   │ │  • Schedule  │ │  • Lock/Unlock  │     │  │
│  │  └─────────────┘ └──────────────┘ └─────────────────┘     │  │
│  │  ┌─────────────┐ ┌──────────────────────────────────┐      │  │
│  │  │ IFeedService│ │ IBlobStorageService              │      │  │
│  │  │  • Posts    │ │  • Upload (avatars, media)       │      │  │
│  │  │  • Likes    │ │  • Delete                        │      │  │
│  │  │  • Comments │ └──────────────────────────────────┘      │  │
│  │  └─────────────┘                                           │  │
│  └────────────────────────────────────────────────────────────┘  │
│                              │                                   │
├──────────────────────────────▼───────────────────────────────────┤
│                   DATA ACCESS LAYER                              │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐  │
│  │  Entity Framework Core 10 (Code-First)                     │  │
│  │                                                            │  │
│  │  DbContext: CricketSocialDbContext                         │  │
│  │  Provider:  Pomelo.EntityFrameworkCore.MySql               │  │
│  │                                                            │  │
│  │  Repositories (Generic + Specialized):                     │  │
│  │  ┌───────────────┐ ┌───────────────┐ ┌─────────────────┐  │  │
│  │  │IRepository<T> │ │IBoardRepo     │ │ITournamentRepo  │  │  │
│  │  │  • GetById    │ │  • WithFans   │ │  • WithMatches  │  │  │
│  │  │  • GetAll     │ │  • Search     │ │  • Upcoming     │  │  │
│  │  │  • Add/Update │ │               │ │                 │  │  │
│  │  │  • Delete     │ └───────────────┘ └─────────────────┘  │  │
│  │  └───────────────┘                                         │  │
│  └────────────────────────────────────────────────────────────┘  │
│                              │                                   │
├──────────────────────────────▼───────────────────────────────────┤
│                     DATABASE LAYER                               │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐  │
│  │                  MySQL 9.6 (29 Tables)                      │  │
│  │                                                            │  │
│  │  Identity:    AspNetUsers, AspNetRoles, AspNetUserClaims,  │  │
│  │               AspNetUserLogins, AspNetUserRoles,           │  │
│  │               AspNetUserTokens, AspNetRoleClaims           │  │
│  │                                                            │  │
│  │  Domain:      Boards, Rosters, RosterMembers,              │  │
│  │               Tournaments, MatchSchedules, Grounds,        │  │
│  │               Scorecards, InningsScores, BattingEntries,   │  │
│  │               BowlingEntries, BallByBallEntries,           │  │
│  │               Feeds, FeedComments, BuddyRelations,         │  │
│  │               BoardFans, BoardDirectors, BoardSponsors,    │  │
│  │               PlayerStatistics, PointsTables, Umpires,     │  │
│  │               LeagueApplications                           │  │
│  │                                                            │  │
│  │  Migration:   __EFMigrationsHistory                        │  │
│  └────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────┘
```

---

## 3. ENTITY RELATIONSHIP DIAGRAM (KEY RELATIONSHIPS)

```
                    ┌──────────────────┐
                    │  ApplicationUser │
                    │──────────────────│
                    │ Id (PK)          │
                    │ FirstName        │
                    │ LastName         │
                    │ Email            │
                    │ ProfileImageUrl  │
                    │ City / Country   │
                    │ BattingStyle     │
                    │ BowlingStyle     │
                    │ PlayerRole       │
                    └────────┬─────────┘
                             │
          ┌──────────────────┼──────────────────────────────┐
          │ 1:N              │ 1:N                          │ M:N
          ▼                  ▼                              ▼
  ┌───────────────┐  ┌─────────────┐              ┌──────────────┐
  │    Board      │  │    Feed     │              │ BuddyRelation│
  │───────────────│  │─────────────│              │──────────────│
  │ Id (PK)       │  │ Id (PK)     │              │ UserId (FK)  │
  │ Name          │  │ Content     │              │ BuddyId (FK) │
  │ BoardType     │  │ MediaUrl    │              │ Status        │
  │ OwnerId (FK)  │  │ UserId (FK) │              └──────────────┘
  │ Description   │  │ LikesCount  │
  └───────┬───────┘  └──────┬──────┘
          │                  │ 1:N
          │                  ▼
          │          ┌──────────────┐
          │          │ FeedComment  │
          │          │──────────────│
          │          │ FeedId (FK)  │
          │          │ UserId (FK)  │
          │          │ Content      │
          │          └──────────────┘
          │
    ┌─────┼──────────────────┬──────────────────┐
    │ 1:N │ M:N              │ 1:N              │ 1:N
    ▼     ▼                  ▼                  ▼
┌────────┐ ┌──────────┐ ┌────────────┐  ┌──────────────┐
│Roster  │ │ BoardFan │ │Tournament  │  │BoardDirector │
│────────│ │──────────│ │────────────│  │──────────────│
│Id (PK) │ │BoardId   │ │Id (PK)     │  │BoardId (FK)  │
│Name    │ │UserId    │ │Name        │  │UserId (FK)   │
│BoardId │ └──────────┘ │Format      │  └──────────────┘
└───┬────┘              │OversPerInn │
    │ 1:N               │BoardId(FK) │
    ▼                   └─────┬──────┘
┌────────────┐                │ 1:N
│RosterMember│                ▼
│────────────│         ┌──────────────┐
│RosterId(FK)│         │MatchSchedule │
│UserId (FK) │         │──────────────│
│Role        │         │TournamentId  │
│Status      │         │HomeTeamId(FK)│
└────────────┘         │AwayTeamId(FK)│
                       │GroundId (FK) │
                       │ScheduledAt   │
                       │Status        │
                       └──────┬───────┘
                              │ 1:1
                              ▼
                       ┌──────────────┐
                       │  Scorecard   │
                       │──────────────│
                       │ MatchId (FK) │
                       │ TossWonBy    │
                       │ TossDecision │
                       │ IsLocked     │
                       └──────┬───────┘
                              │ 1:N
                              ▼
                       ┌──────────────┐
                       │ InningsScore │
                       │──────────────│
                       │ScorecardId   │
                       │InningsNumber │
                       │BattingTeamId │
                       │TotalRuns     │
                       │TotalWickets  │
                       │TotalOvers    │
                       └──────┬───────┘
                              │
                    ┌─────────┼─────────┐
                    │ 1:N     │ 1:N     │ 1:N
                    ▼         ▼         ▼
             ┌──────────┐ ┌────────┐ ┌───────────┐
             │ Batting  │ │Bowling │ │BallByBall │
             │ Entry    │ │ Entry  │ │  Entry    │
             │──────────│ │────────│ │───────────│
             │BatsmanId │ │BowlerId│ │OverNumber │
             │RunsScored│ │Overs   │ │BallNumber │
             │BallsFaced│ │Wickets │ │Runs       │
             │Fours     │ │Maidens │ │IsWicket   │
             │Sixes     │ │RunsConc│ │Commentary │
             └──────────┘ └────────┘ └───────────┘
```

---

## 4. FRONTEND ARCHITECTURE

```
┌─────────────────────────────────────────────────────────────────┐
│                  React 18 SPA (Vite Build)                      │
│                                                                  │
│  ┌───────────────────────────────────────────────────────────┐   │
│  │                    React Router v6                         │   │
│  │                                                           │   │
│  │  Public Routes:           Protected Routes:               │   │
│  │  /  → LandingPage         /dashboard → DashboardPage      │   │
│  │  /login → LoginPage       /profile   → ProfilePage        │   │
│  │  /register → RegisterPage /boards/:id → BoardDetailPage   │   │
│  │                           /feed → FeedPage                │   │
│  │                           /matches/:id/live → LiveScoring │   │
│  └───────────────────────────────────────────────────────────┘   │
│                              │                                   │
│  ┌───────────────────────────▼───────────────────────────────┐   │
│  │                   State Management                        │   │
│  │                                                           │   │
│  │  ┌──────────────────┐    ┌────────────────────────────┐   │   │
│  │  │ Zustand Store    │    │ React Query Cache           │   │   │
│  │  │                  │    │                              │   │   │
│  │  │ • user           │    │ • ['profile']               │   │   │
│  │  │ • token          │    │ • ['myBoards']              │   │   │
│  │  │ • isAuthenticated│    │ • ['myStats', userId]       │   │   │
│  │  │ • login()        │    │ • ['feed']                  │   │   │
│  │  │ • logout()       │    │ • ['board', id]             │   │   │
│  │  │ • updateUser()   │    │ • ['upcomingTournaments']   │   │   │
│  │  │                  │    │ • ['rosters', boardId]      │   │   │
│  │  │ Persisted to     │    │                              │   │   │
│  │  │ localStorage     │    │ 5-min stale time, 1 retry   │   │   │
│  │  └──────────────────┘    └────────────────────────────┘   │   │
│  └───────────────────────────────────────────────────────────┘   │
│                              │                                   │
│  ┌───────────────────────────▼───────────────────────────────┐   │
│  │                Communication Layer                        │   │
│  │                                                           │   │
│  │  ┌─────────────────────┐    ┌──────────────────────────┐  │   │
│  │  │ Axios HTTP Client   │    │ SignalR Client            │  │   │
│  │  │                     │    │                            │  │   │
│  │  │ Base: /api/v1       │    │ Hub: /hubs/scoring        │  │   │
│  │  │ JWT Interceptor     │    │ Auto-reconnect            │  │   │
│  │  │ 401 → /login        │    │                            │  │   │
│  │  │                     │    │ Events:                    │  │   │
│  │  │ Services:           │    │ • ReceiveScoreUpdate      │  │   │
│  │  │ • authService       │    │ • BallRecorded            │  │   │
│  │  │ • userService       │    │ • WicketFallen            │  │   │
│  │  │ • boardService      │    │ • InningsBreak            │  │   │
│  │  │ • rosterService     │    │                            │  │   │
│  │  │ • tournamentService │    │ Hook: useLiveScoring()    │  │   │
│  │  │ • scoringService    │    │ • liveScore               │  │   │
│  │  │ • feedService       │    │ • scorecard               │  │   │
│  │  └─────────────────────┘    │ • lastBall                │  │   │
│  │                              │ • isConnected             │  │   │
│  │                              └──────────────────────────┘  │   │
│  └───────────────────────────────────────────────────────────┘   │
│                                                                  │
│  Styling: Tailwind CSS 3.4 + Custom brand theme                 │
│  Icons: Lucide React + Legacy cricket PNG assets (84 images)    │
│  Forms: React Hook Form                                          │
│  Dates: date-fns                                                 │
└──────────────────────────────────────────────────────────────────┘
```

---

## 5. AUTHENTICATION FLOW

```
┌──────────┐                    ┌──────────────┐                ┌─────────┐
│  Browser  │                    │  ASP.NET API │                │  MySQL  │
└─────┬────┘                    └──────┬───────┘                └────┬────┘
      │                                │                             │
      │  POST /api/v1/auth/register    │                             │
      │  {firstName, lastName,         │                             │
      │   email, phone, password}      │                             │
      │──────────────────────────────▶│                             │
      │                                │  CREATE user (Identity)     │
      │                                │────────────────────────────▶│
      │                                │◀────────────────────────────│
      │                                │  Generate JWT + Refresh     │
      │  {token, refreshToken, user}   │                             │
      │◀──────────────────────────────│                             │
      │                                │                             │
      │  Zustand: store token          │                             │
      │  localStorage: persist         │                             │
      │                                │                             │
      │  GET /api/v1/users/me          │                             │
      │  Authorization: Bearer {JWT}   │                             │
      │──────────────────────────────▶│                             │
      │                                │  Validate JWT               │
      │                                │  Extract Claims (sub, email)│
      │                                │  Query user                 │
      │                                │────────────────────────────▶│
      │  {id, firstName, lastName,     │◀────────────────────────────│
      │   email, city, battingStyle..} │                             │
      │◀──────────────────────────────│                             │
      │                                │                             │
      │  [On 401 Response]             │                             │
      │  Axios interceptor:            │                             │
      │  → Clear localStorage          │                             │
      │  → Redirect to /login          │                             │
```

---

## 6. LIVE SCORING (SIGNALR) FLOW

```
┌─────────┐     ┌─────────┐                ┌──────────────┐      ┌───────┐
│ Scorer  │     │ Viewer  │                │  ScoringHub   │      │ MySQL │
│ Browser │     │ Browser │                │  (SignalR)    │      │       │
└────┬────┘     └────┬────┘                └──────┬───────┘      └───┬───┘
     │               │                            │                  │
     │               │  JoinMatch(matchId)         │                  │
     │               │───────────────────────────▶│                  │
     │               │                            │ Add to group     │
     │               │                            │ "match_{id}"     │
     │               │                            │                  │
     │  RecordBall(ballUpdate)                    │                  │
     │──────────────────────────────────────────▶│                  │
     │               │                            │  Save to DB      │
     │               │                            │─────────────────▶│
     │               │                            │◀─────────────────│
     │               │                            │                  │
     │               │  BallRecorded(ballData)    │                  │
     │               │◀──────────────────────────│                  │
     │               │                            │                  │
     │               │  ReceiveScoreUpdate(score) │                  │
     │               │◀──────────────────────────│  Broadcast to    │
     │               │                            │  all in group    │
     │                                            │                  │
     │  [Wicket falls]                            │                  │
     │  WicketFallen()                            │                  │
     │──────────────────────────────────────────▶│                  │
     │               │  WicketFallen(data)        │                  │
     │               │◀──────────────────────────│                  │
```

---

## 7. CI/CD PIPELINE

```
┌──────────┐     ┌──────────────┐     ┌────────────────┐     ┌──────────┐
│  GitHub  │────▶│ GitHub       │────▶│  Build & Test   │────▶│  Deploy  │
│  Push    │     │ Actions      │     │                 │     │          │
│  (main/  │     │ Trigger      │     │  • dotnet build │     │  Azure   │
│  develop)│     │              │     │  • dotnet test  │     │  App     │
└──────────┘     └──────────────┘     │  • npm build    │     │  Service │
                                       │  • Docker build │     │          │
                                       └────────────────┘     └──────────┘
```

---

## 8. TECH STACK SUMMARY

```
┌─────────────────────────────────────────────────────────────┐
│                    TECHNOLOGY STACK                          │
├──────────────┬──────────────────────────────────────────────┤
│ FRONTEND     │ React 18, TypeScript 5.6, Vite 6            │
│              │ Tailwind CSS 3.4, React Router 6             │
│              │ Zustand 5 (state), React Query 5 (cache)    │
│              │ React Hook Form 7, Axios 1.7                │
│              │ @microsoft/signalr 8, date-fns 4            │
│              │ Lucide React (icons)                         │
├──────────────┼──────────────────────────────────────────────┤
│ BACKEND      │ ASP.NET Core 10, C# 13                      │
│              │ Entity Framework Core 10 (Code-First)        │
│              │ ASP.NET Core Identity (Auth)                 │
│              │ JWT Bearer Tokens                            │
│              │ SignalR (WebSocket real-time)                │
│              │ Swagger / OpenAPI                            │
│              │ Pomelo MySQL Provider                        │
├──────────────┼──────────────────────────────────────────────┤
│ DATABASE     │ MySQL 9.6 (29 tables)                       │
│              │ 7 Identity tables + 21 Domain + 1 Migration │
├──────────────┼──────────────────────────────────────────────┤
│ INFRA        │ Docker, Docker Compose                       │
│              │ GitHub Actions CI/CD                         │
│              │ Azure App Service (target)                   │
│              │ Azure Blob Storage (media)                   │
├──────────────┼──────────────────────────────────────────────┤
│ LOCAL DEV    │ macOS, .NET SDK 10, Node 23, MySQL 9.6      │
│              │ Vite dev server (:5173)                      │
│              │ Kestrel (:5001) + Swagger UI                │
└──────────────┴──────────────────────────────────────────────┘
```

---

## 9. DASHBOARD LAYOUT (UI ARCHITECTURE)

```
┌─────────────────────────────────────────────────────────────────────┐
│  Top Navigation Bar (fixed, bg-brand-dark)                         │
│  ┌──────┐  ┌─────────────────────────┐  🔔  ┌──┐ Name  [Logout]  │
│  │ Logo │  │     Search Bar          │      │MV│                  │
│  └──────┘  └─────────────────────────┘      └──┘                  │
├────────────┬────────────────────────────────────────┬──────────────┤
│ Left       │                                        │ Right        │
│ Sidebar    │         Main Content Area              │ Sidebar      │
│ (w-64)     │         (flexible width)               │ (w-72)       │
│            │                                        │              │
│ ┌────────┐ │  Content changes based on              │ Buddies You  │
│ │Profile │ │  active sidebar menu:                  │ May Know     │
│ │Card    │ │                                        │ ┌──────────┐ │
│ │ MV     │ │  • My Score    → Stats cards           │ │ Player 1 │ │
│ │Manish V│ │  • Pitch       → Social feed           │ │ Player 2 │ │
│ │View →  │ │  • Events      → Matches list          │ │ Player 3 │ │
│ │0 0 0   │ │  • My Fans     → Fan list              │ └──────────┘ │
│ ├────────┤ │  • I Am Fan Of → Following list         │              │
│ │📊 Score│ │  • My Board    → Board cards            │ Quick Links  │
│ │📢 Pitch│ │  • My Buddies  → Buddy list             │ • Feed       │
│ │📅Events│ │  • Compare     → Player compare         │ • Leaderboard│
│ │👥 Fans │ │  • Cricket Book→ Match history           │ • Tournaments│
│ │⭐ FanOf│ │  • Invoices    → Payment history         │ • Help       │
│ │🏟️Board │ │                                         │              │
│ │🤝Buddy │ │                                         │ ┌──────────┐ │
│ │⚖️Compar│ │                                         │ │   Ad     │ │
│ │📖 Book │ │                                         │ │  Space   │ │
│ │🧾Invoic│ │                                         │ └──────────┘ │
│            │                                        │              │
└────────────┴────────────────────────────────────────┴──────────────┘
```
