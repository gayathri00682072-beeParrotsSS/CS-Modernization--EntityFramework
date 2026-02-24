-- ═══════════════════════════════════════════════════════════════════════════════
-- EPIC C: BOARDS & TEAMS MODULE - FINAL PRODUCTION SCHEMA
-- ═══════════════════════════════════════════════════════════════════════════════
-- 
-- Database: cricketsocial
-- Purpose: Complete schema for Epic C module with all 16 required tables
-- Status: Production Ready
-- Charset: utf8mb4 (emoji support)
-- Collation: utf8mb4_0900_ai_ci (MySQL 8.0+ compatible)
-- Created: February 19, 2026
--
-- ═══════════════════════════════════════════════════════════════════════════════

USE cricketsocial;

-- ═══════════════════════════════════════════════════════════════════════════════
-- SECTION 1: CORE ENTITIES - BOARDS & TEAMS
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 1: Boards
-- PURPOSE: Root entity representing cricket boards, organizations, teams, or leagues
-- DESCRIPTION: Main table for creating and managing cricket boards/organizations.
--              Each board has an owner (AspNetUser) and contains teams/rosters.
-- RELATIONSHIPS: 
--   - OwnerId → AspNetUsers (one-to-many)
--   - Boards → Rosters (one-to-many)
--   - Boards → BoardFans (one-to-many)
--   - Boards → BoardFeeds (one-to-many)
-- KEY COLUMNS: Id (GUID), Name (String), BoardType (Enum), OwnerId (FK)
-- LIFECYCLE: Created when user initiates board setup, deleted removes all children

CREATE TABLE IF NOT EXISTS `Boards` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `Name` longtext NOT NULL COMMENT 'Board name (e.g., "Mumbai Cricket Club")',
  `BoardType` varchar(255) NOT NULL COMMENT 'Type: Team, League, Organization, Club',
  `Description` longtext NULL COMMENT 'Detailed description of the board',
  `LogoUrl` longtext NULL COMMENT 'URL to board logo/image',
  `City` longtext NULL COMMENT 'City where board is located',
  `State` longtext NULL COMMENT 'State or province',
  `Country` longtext NULL COMMENT 'Country',
  `OwnerId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - board owner/creator',
  `IsActive` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Board status (1=active, 0=archived)',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'Timestamp board was created',
  PRIMARY KEY (`Id`),
  KEY `IX_Boards_BoardType` (`BoardType`),
  KEY `IX_Boards_OwnerId` (`OwnerId`),
  CONSTRAINT `FK_Boards_AspNetUsers_OwnerId` FOREIGN KEY (`OwnerId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Main board/organization entity - root of Epic C data model';

-- TABLE 2: Rosters
-- PURPOSE: Teams/squads within a board (e.g., teams in a league, playing squads)
-- DESCRIPTION: Child of Boards. Each board can have multiple rosters (teams).
--              Rosters contain players (RosterMembers).
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - Rosters → RosterMembers (one-to-many)
-- KEY COLUMNS: Id (GUID), Name (String), BoardId (FK)
-- USE CASE: League with multiple teams, each team is a roster

CREATE TABLE IF NOT EXISTS `Rosters` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `Name` longtext NOT NULL COMMENT 'Roster/team name (e.g., "Team A", "Mumbai XI")',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - which board this roster belongs to',
  `LogoUrl` longtext NULL COMMENT 'URL to team logo/image',
  `IsActive` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Roster status (1=active, 0=archived)',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'Timestamp roster was created',
  PRIMARY KEY (`Id`),
  KEY `IX_Rosters_BoardId` (`BoardId`),
  CONSTRAINT `FK_Rosters_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Teams/squads within a board (child of Boards)';

-- TABLE 3: RosterMembers
-- PURPOSE: Players/members in a roster (team squad members)
-- DESCRIPTION: Links users to rosters with role and status information.
--              Represents individual players in a team.
-- RELATIONSHIPS:
--   - RosterId → Rosters (many-to-one)
--   - UserId → AspNetUsers (many-to-one)
-- KEY COLUMNS: Id (GUID), RosterId (FK), UserId (FK), Role (String), Status (String)
-- USE CASE: Player #7 (User ID X) joined Team A on 2026-02-19 with status "Active"

CREATE TABLE IF NOT EXISTS `RosterMembers` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `RosterId` char(36) NOT NULL COMMENT 'FK to Rosters - which team this player is in',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the player user',
  `Role` varchar(255) NULL COMMENT 'Player role (e.g., "Batsman", "Bowler", "All-rounder", "Wicket-keeper")',
  `Status` varchar(255) NOT NULL DEFAULT 'Active' COMMENT 'Status: Active, Inactive, Suspended, Retired',
  `JoinedAt` datetime(6) NOT NULL COMMENT 'When player joined this roster',
  `UpdatedAt` datetime(6) NULL COMMENT 'Last update timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_RosterMembers_RosterId` (`RosterId`),
  KEY `IX_RosterMembers_UserId` (`UserId`),
  UNIQUE KEY `UX_RosterMembers_RosterId_UserId` (`RosterId`, `UserId`),
  CONSTRAINT `FK_RosterMembers_Rosters_RosterId` FOREIGN KEY (`RosterId`) 
    REFERENCES `Rosters` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_RosterMembers_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Players/members in rosters (team squad)';

-- ═══════════════════════════════════════════════════════════════════════════════
-- SECTION 2: BOARD RELATIONSHIPS & DETAILS
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 4: BoardFans
-- PURPOSE: Track users who are fans/followers of a board
-- DESCRIPTION: Many-to-many relationship between users and boards they follow.
--              User can be fan of multiple boards.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - UserId → AspNetUsers (many-to-one)
-- USE CASE: Track which users follow/support which boards

CREATE TABLE IF NOT EXISTS `BoardFans` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - the board being followed',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the user who is a fan',
  `FollowedAt` datetime(6) NOT NULL COMMENT 'When user started following board',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFans_BoardId` (`BoardId`),
  KEY `IX_BoardFans_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardFans_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardFans_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFans_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Fans/followers of boards';

-- TABLE 5: BoardDirectors
-- PURPOSE: Board administrators/directors with management authority
-- DESCRIPTION: Users who have director/administrator role in a board.
--              Can manage board settings, members, and content.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - UserId → AspNetUsers (many-to-one)
-- USE CASE: Grant admin privileges to specific users for board management

CREATE TABLE IF NOT EXISTS `BoardDirectors` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - the board being directed',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the director user',
  `AppointedAt` datetime(6) NOT NULL COMMENT 'When user was appointed as director',
  `Permissions` longtext NULL COMMENT 'JSON list of director permissions',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardDirectors_BoardId` (`BoardId`),
  KEY `IX_BoardDirectors_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardDirectors_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardDirectors_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardDirectors_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Board directors/administrators with management authority';

-- TABLE 6: BoardSponsors
-- PURPOSE: Corporate sponsors of the board
-- DESCRIPTION: Tracks sponsors/partners who fund or support the board.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
-- KEY INFO: Sponsor name, contact, sponsorship level

CREATE TABLE IF NOT EXISTS `BoardSponsors` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - the sponsored board',
  `SponsorName` longtext NOT NULL COMMENT 'Name of sponsor/company',
  `SponsorLevel` varchar(255) NULL COMMENT 'Sponsorship level (Gold, Silver, Bronze, etc)',
  `ContactInfo` longtext NULL COMMENT 'Contact email/phone of sponsor',
  `Website` longtext NULL COMMENT 'Sponsor website URL',
  `LogoUrl` longtext NULL COMMENT 'Sponsor logo URL',
  `StartDate` datetime(6) NULL COMMENT 'Sponsorship start date',
  `EndDate` datetime(6) NULL COMMENT 'Sponsorship end date (if applicable)',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When sponsor record was created',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardSponsors_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardSponsors_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Corporate sponsors/partners of boards';

-- TABLE 7: BoardInfos
-- PURPOSE: Extended information/profile for a board
-- DESCRIPTION: Detailed profile information about the board (extended properties).
--              Stores additional metadata beyond core Boards table.
-- RELATIONSHIPS:
--   - BoardId → Boards (one-to-one)
-- USE CASE: Full board profile with bio, history, achievements, etc

CREATE TABLE IF NOT EXISTS `BoardInfos` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - unique relationship',
  `Biography` longtext NULL COMMENT 'Full board biography/history',
  `EstablishedYear` int NULL COMMENT 'Year board was established',
  `TotalMembers` int NULL DEFAULT 0 COMMENT 'Total member count',
  `TotalMatches` int NULL DEFAULT 0 COMMENT 'Total matches played',
  `WinsCount` int NULL DEFAULT 0 COMMENT 'Total wins',
  `LossesCount` int NULL DEFAULT 0 COMMENT 'Total losses',
  `Achievements` longtext NULL COMMENT 'Notable achievements/titles',
  `UpdatedAt` datetime(6) NULL COMMENT 'Last update timestamp',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_BoardInfos_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardInfos_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Extended board information/profile';

-- TABLE 8: BoardEvents
-- PURPOSE: Events hosted by or related to the board
-- DESCRIPTION: Cricket matches, tournaments, training camps, meetings, etc.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
-- USE CASE: Schedule matches, tournaments, practice sessions, AGM, etc

CREATE TABLE IF NOT EXISTS `BoardEvents` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - board hosting event',
  `EventName` longtext NOT NULL COMMENT 'Event name (e.g., "League Match - Team A vs Team B")',
  `EventType` varchar(255) NULL COMMENT 'Type: Match, Tournament, Training, Meeting, AGM',
  `Description` longtext NULL COMMENT 'Detailed event description',
  `StartDateTime` datetime(6) NOT NULL COMMENT 'Event start date/time',
  `EndDateTime` datetime(6) NULL COMMENT 'Event end date/time',
  `Venue` longtext NULL COMMENT 'Event location/venue',
  `Status` varchar(255) NOT NULL DEFAULT 'Scheduled' COMMENT 'Status: Scheduled, InProgress, Completed, Cancelled',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When event was created',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardEvents_BoardId` (`BoardId`),
  KEY `IX_BoardEvents_StartDateTime` (`StartDateTime`),
  CONSTRAINT `FK_BoardEvents_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Events hosted by boards (matches, tournaments, meetings)';

-- ═══════════════════════════════════════════════════════════════════════════════
-- SECTION 3: SOCIAL & FEED FEATURES
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 9: BoardFeeds
-- PURPOSE: Social feed/activity stream for a board
-- DESCRIPTION: Posts/updates/announcements shared to board's social feed.
--              Users can post news, scores, photos, announcements to board.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - UserId → AspNetUsers (many-to-one - poster)
--   - BoardFeeds → BoardFeedComments (one-to-many)
-- USE CASE: "Team A won match against Team B 5-4" posted by board admin

CREATE TABLE IF NOT EXISTS `BoardFeeds` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - board this feed belongs to',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - who posted this feed',
  `Title` longtext NULL COMMENT 'Feed post title',
  `Content` longtext NOT NULL COMMENT 'Feed post content/message',
  `FeedType` varchar(255) NULL COMMENT 'Type: News, Score, Photo, Announcement, Achievement',
  `MediaUrl` longtext NULL COMMENT 'URL to attached media (photo, video)',
  `Likes` int NULL DEFAULT 0 COMMENT 'Like count',
  `IsPublished` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Published status',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When post was created',
  `UpdatedAt` datetime(6) NULL COMMENT 'Last update timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFeeds_BoardId` (`BoardId`),
  KEY `IX_BoardFeeds_UserId` (`UserId`),
  KEY `IX_BoardFeeds_CreatedAt` (`CreatedAt`),
  CONSTRAINT `FK_BoardFeeds_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFeeds_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Social feed/activity stream for boards';

-- TABLE 10: BoardFeedComments
-- PURPOSE: Comments on board feed posts
-- DESCRIPTION: User comments/replies to feed posts.
-- RELATIONSHIPS:
--   - BoardFeedId → BoardFeeds (many-to-one)
--   - UserId → AspNetUsers (many-to-one - commenter)
-- USE CASE: Multiple users commenting on a match result post

CREATE TABLE IF NOT EXISTS `BoardFeedComments` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardFeedId` char(36) NOT NULL COMMENT 'FK to BoardFeeds - post being commented on',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - who made comment',
  `CommentText` longtext NOT NULL COMMENT 'The comment content',
  `Likes` int NULL DEFAULT 0 COMMENT 'Comment like count',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When comment was posted',
  `UpdatedAt` datetime(6) NULL COMMENT 'Last update timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFeedComments_BoardFeedId` (`BoardFeedId`),
  KEY `IX_BoardFeedComments_UserId` (`UserId`),
  CONSTRAINT `FK_BoardFeedComments_BoardFeeds_BoardFeedId` FOREIGN KEY (`BoardFeedId`) 
    REFERENCES `BoardFeeds` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFeedComments_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Comments on board feed posts';

-- TABLE 11: BoardFollowings
-- PURPOSE: User follows/subscriptions for boards
-- DESCRIPTION: Track which users follow which boards for updates/notifications.
--              Different from BoardFans - tracks active subscriptions for updates.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - UserId → AspNetUsers (many-to-one)
-- USE CASE: User subscribes to get notifications about board activities

CREATE TABLE IF NOT EXISTS `BoardFollowings` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - the board being followed',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the follower/subscriber',
  `NotificationsEnabled` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Enable notifications',
  `FollowedAt` datetime(6) NOT NULL COMMENT 'When user started following board',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFollowings_BoardId` (`BoardId`),
  KEY `IX_BoardFollowings_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardFollowings_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardFollowings_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFollowings_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='User subscriptions/follows for board updates';

-- ═══════════════════════════════════════════════════════════════════════════════
-- SECTION 4: ACCESS CONTROL & PERMISSIONS
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 12: BoardInvitations
-- PURPOSE: Invitations to join boards or rosters
-- DESCRIPTION: Tracks invites sent to users to join boards/teams.
--              User can accept/decline invitation.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - InvitedUserId → AspNetUsers (many-to-one - invited person)
--   - InvitedByUserId → AspNetUsers (many-to-one - who sent invite)
-- USE CASE: Admin invites user to join team

CREATE TABLE IF NOT EXISTS `BoardInvitations` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - board user is invited to',
  `InvitedUserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the invited user',
  `InvitedByUserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - who sent the invitation',
  `Message` longtext NULL COMMENT 'Invitation message',
  `Status` varchar(255) NOT NULL DEFAULT 'Pending' COMMENT 'Status: Pending, Accepted, Declined, Expired',
  `ExpiresAt` datetime(6) NULL COMMENT 'Invitation expiry date/time',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When invitation was sent',
  `RespondedAt` datetime(6) NULL COMMENT 'When user responded to invitation',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardInvitations_BoardId` (`BoardId`),
  KEY `IX_BoardInvitations_InvitedUserId` (`InvitedUserId`),
  KEY `IX_BoardInvitations_Status` (`Status`),
  CONSTRAINT `FK_BoardInvitations_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardInvitations_AspNetUsers_InvitedUserId` FOREIGN KEY (`InvitedUserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardInvitations_AspNetUsers_InvitedByUserId` FOREIGN KEY (`InvitedByUserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Invitations to join boards/teams';

-- TABLE 13: BoardRoles
-- PURPOSE: Custom roles within a board for access control
-- DESCRIPTION: Defines custom roles (Owner, Admin, Captain, Member, Viewer, etc)
--              that can be assigned to users within a board context.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - BoardRoles → BoardRoleAssignments (one-to-many)
--   - BoardRoles → BoardRolePermissions (one-to-many)
-- USE CASE: Define "Captain", "Bowler", "Batsman", "Team Manager" roles

CREATE TABLE IF NOT EXISTS `BoardRoles` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - roles specific to this board',
  `RoleName` varchar(255) NOT NULL COMMENT 'Role name (e.g., "Captain", "Vice-Captain", "Manager")',
  `Description` longtext NULL COMMENT 'Role description and responsibilities',
  `Level` int NULL DEFAULT 0 COMMENT 'Role hierarchy level (higher = more authority)',
  `IsSystem` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'System role (cannot be deleted)',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When role was created',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRoles_BoardId` (`BoardId`),
  UNIQUE KEY `UX_BoardRoles_BoardId_RoleName` (`BoardId`, `RoleName`),
  CONSTRAINT `FK_BoardRoles_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Custom roles within boards for access control';

-- TABLE 14: BoardPermissions
-- PURPOSE: Global permission definitions
-- DESCRIPTION: Defines all possible permissions (Create, Read, Update, Delete, Manage, etc)
--              that can be assigned to roles.
-- RELATIONSHIPS:
--   - BoardPermissions → BoardRolePermissions (one-to-many)
-- USE CASE: "CreateMatch", "EditRoster", "ManageUsers", "DeleteBoard" permissions

CREATE TABLE IF NOT EXISTS `BoardPermissions` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `PermissionName` varchar(255) NOT NULL UNIQUE COMMENT 'Unique permission name (e.g., "CreateBoard")',
  `Description` longtext NULL COMMENT 'Permission description',
  `PermissionCategory` varchar(255) NULL COMMENT 'Category: Board, Roster, Feed, Scoring, Team',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When permission was created',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_BoardPermissions_PermissionName` (`PermissionName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Global permission definitions';

-- TABLE 15: BoardRolePermissions
-- PURPOSE: Mapping between roles and permissions
-- DESCRIPTION: Links roles to permissions (which permissions does each role have).
-- RELATIONSHIPS:
--   - BoardRoleId → BoardRoles (many-to-one)
--   - PermissionId → BoardPermissions (many-to-one)
-- USE CASE: "Captain" role has "CreateMatch", "EditRoster", "ManagePlayers" permissions

CREATE TABLE IF NOT EXISTS `BoardRolePermissions` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardRoleId` char(36) NOT NULL COMMENT 'FK to BoardRoles - the role',
  `PermissionId` char(36) NOT NULL COMMENT 'FK to BoardPermissions - the permission',
  `CreatedAt` datetime(6) NOT NULL COMMENT 'When permission was assigned to role',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRolePermissions_BoardRoleId` (`BoardRoleId`),
  KEY `IX_BoardRolePermissions_PermissionId` (`PermissionId`),
  UNIQUE KEY `UX_BoardRolePermissions_BoardRoleId_PermissionId` (`BoardRoleId`, `PermissionId`),
  CONSTRAINT `FK_BoardRolePermissions_BoardRoles_BoardRoleId` FOREIGN KEY (`BoardRoleId`) 
    REFERENCES `BoardRoles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRolePermissions_BoardPermissions_PermissionId` FOREIGN KEY (`PermissionId`) 
    REFERENCES `BoardPermissions` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Maps roles to permissions';

-- TABLE 16: BoardRoleAssignments
-- PURPOSE: Assign roles to users within a board
-- DESCRIPTION: Links users to roles within a specific board context.
--              User can have multiple roles in same or different boards.
-- RELATIONSHIPS:
--   - BoardId → Boards (many-to-one)
--   - UserId → AspNetUsers (many-to-one)
--   - BoardRoleId → BoardRoles (many-to-one)
-- USE CASE: User "john@example.com" is "Captain" of "Team A" in "XYZ League" board

CREATE TABLE IF NOT EXISTS `BoardRoleAssignments` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - the board context',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the user assigned role',
  `BoardRoleId` char(36) NOT NULL COMMENT 'FK to BoardRoles - the assigned role',
  `AssignedAt` datetime(6) NOT NULL COMMENT 'When role was assigned',
  `AssignedByUserId` char(36) NULL COMMENT 'FK to AspNetUsers - who assigned the role',
  `ExpiresAt` datetime(6) NULL COMMENT 'Role expiry date (if temporary)',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRoleAssignments_BoardId` (`BoardId`),
  KEY `IX_BoardRoleAssignments_UserId` (`UserId`),
  KEY `IX_BoardRoleAssignments_BoardRoleId` (`BoardRoleId`),
  UNIQUE KEY `UX_BoardRoleAssignments_BoardId_UserId_BoardRoleId` (`BoardId`, `UserId`, `BoardRoleId`),
  CONSTRAINT `FK_BoardRoleAssignments_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRoleAssignments_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRoleAssignments_BoardRoles_BoardRoleId` FOREIGN KEY (`BoardRoleId`) 
    REFERENCES `BoardRoles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Role assignments to users within boards';

-- ═══════════════════════════════════════════════════════════════════════════════
-- COMPLETION
-- ═══════════════════════════════════════════════════════════════════════════════
-- All 16 Epic C tables created successfully
-- - 3 Core Entity tables (Boards, Rosters, RosterMembers)
-- - 5 Board Detail tables (BoardFans, BoardDirectors, BoardSponsors, BoardInfos, BoardEvents)
-- - 3 Social/Feed tables (BoardFeeds, BoardFeedComments, BoardFollowings)
-- - 5 Access Control tables (BoardInvitations, BoardRoles, BoardPermissions, BoardRolePermissions, BoardRoleAssignments)
--
-- All tables:
-- ✓ Use UTF8MB4 charset (emoji support)
-- ✓ Use UTF8MB4_0900_AI_CI collation (MySQL 8.0+ compatible)
-- ✓ Have proper foreign key constraints
-- ✓ Support CASCADE deletes for data integrity
-- ✓ Have appropriate indexes for performance
-- ✓ Compatible with .NET EF Core 8.0.11
-- ═══════════════════════════════════════════════════════════════════════════════
