/*
 Navicat Premium Dump SQL

 Source Server         : LocalDB
 Source Server Type    : SQL Server
 Source Server Version : 12006024 (12.00.6024)
 Source Host           : .:1433
 Source Catalog        : RevPayClientDB
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 12006024 (12.00.6024)
 File Encoding         : 65001

 Date: 19/05/2025 05:08:29
*/


-- ----------------------------
-- Table structure for Users
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type IN ('U'))
	DROP TABLE [dbo].[Users]
GO

CREATE TABLE [dbo].[Users] (
  [Id] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [UserGuid] uniqueidentifier  NOT NULL,
  [IsSystemAccount] bit  NULL,
  [UserName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [NormalizedUserName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Firstname] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Middlename] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Surname] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [SystemName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [PhoneNumber] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [PhoneNumberConfirmed] bit  NULL,
  [Email] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [EmailConfirmed] bit  NULL,
  [NormalizedEmail] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RequireReLogin] bit  NULL,
  [FailedLoginAttempts] int  NULL,
  [UnduplicatedPasswordNumber] int  NULL,
  [PasswordRecoveryLinkDaysValid] int  NULL,
  [FailedPasswordAllowedAttempts] int  NULL,
  [FailedPasswordLockoutMinutes] int  NULL,
  [EmailToRevalidate] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Active] bit  NULL,
  [LockoutEnabled] bit  NULL,
  [LockedOut] bit  NULL,
  [LockoutEnd] datetimeoffset(7)  NULL,
  [Deleted] bit  NULL,
  [LastActivityDate] datetime2(7)  NULL,
  [LastLoginDateUtc] datetime2(7)  NULL,
  [LastIpAddress] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CannotLoginUntilDateUtc] datetime2(7)  NULL,
  [AccessFailedCount] int  NULL,
  [TwoFactorEnabled] bit  NULL,
  [UnduplicatedPasswordsNumber] bit  NULL,
  [PasswordHash] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [PasswordLifetime] int  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RowVersion] timestamp  NULL,
  [SecurityStamp] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [ConcurrencyStamp] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[Users] SET (LOCK_ESCALATION = TABLE)
GO

