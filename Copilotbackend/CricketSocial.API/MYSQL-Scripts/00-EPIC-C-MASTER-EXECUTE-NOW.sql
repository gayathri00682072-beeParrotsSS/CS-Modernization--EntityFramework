-- ═══════════════════════════════════════════════════════════════════════════════
-- 🚀 EPIC C - MASTER EXECUTION SCRIPT - FOR CEO DEMO
-- ═══════════════════════════════════════════════════════════════════════════════
-- ⏱️  EXECUTION TIME: ~2 minutes max
-- 📋 STATUS: PRODUCTION READY
-- 🎯 GOAL: Create all 16 EPIC C tables immediately
-- ═══════════════════════════════════════════════════════════════════════════════

USE cricketsocial;

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 1: DROP EXISTING EPIC C TABLES (If they exist - for clean reset)
-- ═══════════════════════════════════════════════════════════════════════════════
-- Comment out this section if you want to keep existing data
-- Uncomment if you need clean slate

/*
DROP TABLE IF EXISTS BoardRoleAssignments;
DROP TABLE IF EXISTS BoardRolePermissions;
DROP TABLE IF EXISTS BoardPermissions;
DROP TABLE IF EXISTS BoardRoles;
DROP TABLE IF EXISTS BoardFeedComments;
DROP TABLE IF EXISTS BoardFeeds;
DROP TABLE IF EXISTS BoardInvitations;
DROP TABLE IF EXISTS BoardFollowings;
DROP TABLE IF EXISTS BoardEvents;
DROP TABLE IF EXISTS BoardInfos;
DROP TABLE IF EXISTS BoardSponsors;
DROP TABLE IF EXISTS BoardDirectors;
DROP TABLE IF EXISTS BoardFans;
DROP TABLE IF EXISTS RosterMembers;
DROP TABLE IF EXISTS Rosters;
DROP TABLE IF EXISTS Boards;
*/

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 2: CREATE CORE ENTITIES
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 1: Boards (Root Entity)
CREATE TABLE IF NOT EXISTS `Boards` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `Name` longtext NOT NULL COMMENT 'Board name (e.g., "Chennai Super Kings")',
  `BoardType` varchar(255) NOT NULL COMMENT 'Type: Team, League, Organization, Club',
  `Description` longtext NULL COMMENT 'Board description',
  `LogoUrl` longtext NULL COMMENT 'Board logo URL',
  `City` longtext NULL COMMENT 'City location',
  `State` longtext NULL COMMENT 'State/province',
  `Country` longtext NULL COMMENT 'Country',
  `OwnerId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - board creator',
  `IsActive` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Active status (1=active)',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Creation timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_Boards_OwnerId` (`OwnerId`),
  KEY `IX_Boards_BoardType` (`BoardType`),
  CONSTRAINT `FK_Boards_AspNetUsers_OwnerId` FOREIGN KEY (`OwnerId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Main board entity - represents cricket teams/leagues';

-- TABLE 2: Rosters (Team Squads)
CREATE TABLE IF NOT EXISTS `Rosters` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `Name` longtext NOT NULL COMMENT 'Team/squad name',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - parent board',
  `LogoUrl` longtext NULL COMMENT 'Team logo URL',
  `IsActive` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Active status',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Creation timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_Rosters_BoardId` (`BoardId`),
  CONSTRAINT `FK_Rosters_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Team squads within boards';

-- TABLE 3: RosterMembers (Players in Teams)
CREATE TABLE IF NOT EXISTS `RosterMembers` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `RosterId` char(36) NOT NULL COMMENT 'FK to Rosters - which team',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - the player',
  `Role` varchar(255) NULL COMMENT 'Player role: Batsman, Bowler, All-rounder, Wicket-keeper, Captain',
  `Status` varchar(255) NOT NULL DEFAULT 'Active' COMMENT 'Status: Active, Inactive, Suspended, Retired',
  `JoinedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Join timestamp',
  `UpdatedAt` datetime(6) NULL COMMENT 'Last update',
  PRIMARY KEY (`Id`),
  KEY `IX_RosterMembers_RosterId` (`RosterId`),
  KEY `IX_RosterMembers_UserId` (`UserId`),
  UNIQUE KEY `UX_RosterMembers_RosterId_UserId` (`RosterId`, `UserId`),
  CONSTRAINT `FK_RosterMembers_Rosters_RosterId` FOREIGN KEY (`RosterId`) 
    REFERENCES `Rosters` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_RosterMembers_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Players in team rosters';

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 3: CREATE BOARD RELATIONSHIP TABLES
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 4: BoardFans (Followers)
CREATE TABLE IF NOT EXISTS `BoardFans` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - board being followed',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - follower',
  `FollowedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Follow timestamp',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFans_BoardId` (`BoardId`),
  KEY `IX_BoardFans_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardFans_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardFans_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFans_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Fans/followers of boards';

-- TABLE 5: BoardDirectors (Administrators)
CREATE TABLE IF NOT EXISTS `BoardDirectors` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - managed board',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - director/admin',
  `AppointedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Appointment timestamp',
  `Permissions` longtext NULL COMMENT 'JSON permissions list',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardDirectors_BoardId` (`BoardId`),
  KEY `IX_BoardDirectors_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardDirectors_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardDirectors_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardDirectors_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Board administrators/directors';

-- TABLE 6: BoardSponsors
CREATE TABLE IF NOT EXISTS `BoardSponsors` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - sponsored board',
  `SponsorName` longtext NOT NULL COMMENT 'Sponsor company name',
  `SponsorLevel` varchar(255) NULL COMMENT 'Level: Gold, Silver, Bronze',
  `ContactInfo` longtext NULL COMMENT 'Contact info',
  `Website` longtext NULL COMMENT 'Sponsor website',
  `LogoUrl` longtext NULL COMMENT 'Sponsor logo URL',
  `StartDate` datetime(6) NULL COMMENT 'Sponsorship start',
  `EndDate` datetime(6) NULL COMMENT 'Sponsorship end',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardSponsors_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardSponsors_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Corporate sponsors of boards';

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 4: CREATE BOARD DETAILS TABLES
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 7: BoardInfos (Extended Profile)
CREATE TABLE IF NOT EXISTS `BoardInfos` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - one-to-one',
  `Biography` longtext NULL COMMENT 'Board biography',
  `EstablishedYear` int NULL COMMENT 'Establishment year',
  `TotalMembers` int NULL DEFAULT 0 COMMENT 'Total members',
  `TotalMatches` int NULL DEFAULT 0 COMMENT 'Matches played',
  `WinsCount` int NULL DEFAULT 0 COMMENT 'Total wins',
  `LossesCount` int NULL DEFAULT 0 COMMENT 'Total losses',
  `Achievements` longtext NULL COMMENT 'Achievements/titles',
  `UpdatedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_BoardInfos_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardInfos_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Extended board information/profile';

-- TABLE 8: BoardEvents (Matches, Tournaments, Meetings)
CREATE TABLE IF NOT EXISTS `BoardEvents` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - host board',
  `EventName` longtext NOT NULL COMMENT 'Event name',
  `EventType` varchar(255) NULL COMMENT 'Type: Match, Tournament, Training, Meeting',
  `Description` longtext NULL COMMENT 'Event description',
  `StartDateTime` datetime(6) NOT NULL COMMENT 'Start time',
  `EndDateTime` datetime(6) NULL COMMENT 'End time',
  `Venue` longtext NULL COMMENT 'Event venue/location',
  `Status` varchar(255) NOT NULL DEFAULT 'Scheduled' COMMENT 'Status: Scheduled, InProgress, Completed, Cancelled',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardEvents_BoardId` (`BoardId`),
  KEY `IX_BoardEvents_StartDateTime` (`StartDateTime`),
  CONSTRAINT `FK_BoardEvents_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Events hosted by boards';

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 5: CREATE SOCIAL/FEED TABLES
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 9: BoardFeeds (Activity Stream)
CREATE TABLE IF NOT EXISTS `BoardFeeds` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards - board feed',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - poster',
  `Title` longtext NULL COMMENT 'Post title',
  `Content` longtext NOT NULL COMMENT 'Post content',
  `FeedType` varchar(255) NULL COMMENT 'Type: News, Score, Photo, Announcement, Achievement',
  `MediaUrl` longtext NULL COMMENT 'Attached media URL',
  `Likes` int NULL DEFAULT 0 COMMENT 'Like count',
  `IsPublished` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Published status',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `UpdatedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFeeds_BoardId` (`BoardId`),
  KEY `IX_BoardFeeds_UserId` (`UserId`),
  KEY `IX_BoardFeeds_CreatedAt` (`CreatedAt`),
  CONSTRAINT `FK_BoardFeeds_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFeeds_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Social feed/activity stream for boards';

-- TABLE 10: BoardFeedComments
CREATE TABLE IF NOT EXISTS `BoardFeedComments` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardFeedId` char(36) NOT NULL COMMENT 'FK to BoardFeeds - post',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - commenter',
  `CommentText` longtext NOT NULL COMMENT 'Comment content',
  `Likes` int NULL DEFAULT 0 COMMENT 'Comment likes',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `UpdatedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFeedComments_BoardFeedId` (`BoardFeedId`),
  KEY `IX_BoardFeedComments_UserId` (`UserId`),
  CONSTRAINT `FK_BoardFeedComments_BoardFeeds_BoardFeedId` FOREIGN KEY (`BoardFeedId`) 
    REFERENCES `BoardFeeds` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFeedComments_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Comments on board feed posts';

-- TABLE 11: BoardFollowings (Subscriptions)
CREATE TABLE IF NOT EXISTS `BoardFollowings` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers',
  `FollowedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardFollowings_BoardId` (`BoardId`),
  KEY `IX_BoardFollowings_UserId` (`UserId`),
  UNIQUE KEY `UX_BoardFollowings_BoardId_UserId` (`BoardId`, `UserId`),
  CONSTRAINT `FK_BoardFollowings_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardFollowings_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Board subscriptions/followings';

-- TABLE 12: BoardInvitations
CREATE TABLE IF NOT EXISTS `BoardInvitations` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards',
  `InvitedUserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - invited user',
  `InvitedByUserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - who invited',
  `InvitationType` varchar(255) NULL COMMENT 'Type: Membership, Director, Sponsor',
  `Status` varchar(255) NOT NULL DEFAULT 'Pending' COMMENT 'Status: Pending, Accepted, Rejected',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `RespondedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_BoardInvitations_BoardId` (`BoardId`),
  KEY `IX_BoardInvitations_InvitedUserId` (`InvitedUserId`),
  CONSTRAINT `FK_BoardInvitations_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardInvitations_AspNetUsers_InvitedUserId` FOREIGN KEY (`InvitedUserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardInvitations_AspNetUsers_InvitedByUserId` FOREIGN KEY (`InvitedByUserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Board invitations';

-- ═══════════════════════════════════════════════════════════════════════════════
-- STEP 6: CREATE ADVANCED ROLE-BASED ACCESS CONTROL TABLES (Optional)
-- ═══════════════════════════════════════════════════════════════════════════════

-- TABLE 13: BoardRoles
CREATE TABLE IF NOT EXISTS `BoardRoles` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards',
  `RoleName` varchar(255) NOT NULL COMMENT 'Role name: Admin, Manager, Captain, Member',
  `Description` longtext NULL COMMENT 'Role description',
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRoles_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardRoles_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Custom board roles';

-- TABLE 14: BoardPermissions
CREATE TABLE IF NOT EXISTS `BoardPermissions` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `BoardId` char(36) NOT NULL COMMENT 'FK to Boards',
  `PermissionName` varchar(255) NOT NULL COMMENT 'Permission: Edit Board, Manage Members, Update Score, Post Feed',
  `Description` longtext NULL,
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardPermissions_BoardId` (`BoardId`),
  CONSTRAINT `FK_BoardPermissions_Boards_BoardId` FOREIGN KEY (`BoardId`) 
    REFERENCES `Boards` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Board permissions';

-- TABLE 15: BoardRolePermissions (Mapping)
CREATE TABLE IF NOT EXISTS `BoardRolePermissions` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `RoleId` char(36) NOT NULL COMMENT 'FK to BoardRoles',
  `PermissionId` char(36) NOT NULL COMMENT 'FK to BoardPermissions',
  `GrantedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRolePermissions_RoleId` (`RoleId`),
  KEY `IX_BoardRolePermissions_PermissionId` (`PermissionId`),
  UNIQUE KEY `UX_BoardRolePermissions_RoleId_PermissionId` (`RoleId`, `PermissionId`),
  CONSTRAINT `FK_BoardRolePermissions_BoardRoles_RoleId` FOREIGN KEY (`RoleId`) 
    REFERENCES `BoardRoles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRolePermissions_BoardPermissions_PermissionId` FOREIGN KEY (`PermissionId`) 
    REFERENCES `BoardPermissions` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='Maps roles to permissions';

-- TABLE 16: BoardRoleAssignments (User Role Assignment)
CREATE TABLE IF NOT EXISTS `BoardRoleAssignments` (
  `Id` char(36) NOT NULL COMMENT 'Unique identifier (GUID)',
  `UserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - user assigned role',
  `RoleId` char(36) NOT NULL COMMENT 'FK to BoardRoles - role assigned',
  `AssignedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `AssignedByUserId` char(36) NOT NULL COMMENT 'FK to AspNetUsers - who assigned',
  PRIMARY KEY (`Id`),
  KEY `IX_BoardRoleAssignments_UserId` (`UserId`),
  KEY `IX_BoardRoleAssignments_RoleId` (`RoleId`),
  UNIQUE KEY `UX_BoardRoleAssignments_UserId_RoleId` (`UserId`, `RoleId`),
  CONSTRAINT `FK_BoardRoleAssignments_AspNetUsers_UserId` FOREIGN KEY (`UserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRoleAssignments_BoardRoles_RoleId` FOREIGN KEY (`RoleId`) 
    REFERENCES `BoardRoles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_BoardRoleAssignments_AspNetUsers_AssignedByUserId` FOREIGN KEY (`AssignedByUserId`) 
    REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci 
COMMENT='User role assignments';

-- ═══════════════════════════════════════════════════════════════════════════════
-- ✅ ALL 16 EPIC C TABLES CREATED SUCCESSFULLY
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 'EPIC C DATABASE SETUP COMPLETE ✅' as Status;
SELECT COUNT(*) as TotalEpicCTables FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'cricketsocial' 
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
);

-- ═══════════════════════════════════════════════════════════════════════════════
-- Execution Complete - Database Ready for .NET Application
-- ═══════════════════════════════════════════════════════════════════════════════
