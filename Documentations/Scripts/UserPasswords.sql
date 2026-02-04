/*
 Navicat Premium Dump SQL

 Source Server         : Local
 Source Server Type    : SQL Server
 Source Server Version : 12006024 (12.00.6024)
 Source Host           : .:1433
 Source Catalog        : RevPayClientDb
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 12006024 (12.00.6024)
 File Encoding         : 65001

 Date: 06/02/2025 10:49:30
*/


-- ----------------------------
-- Table structure for UserPasswords
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[UserPasswords]') AND type IN ('U'))
	DROP TABLE [dbo].[UserPasswords]
GO

CREATE TABLE [dbo].[UserPasswords] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [UserId] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Password] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [PasswordFormat] int  NOT NULL,
  [PasswordSalt] nvarchar(2000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Status] int  NOT NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[UserPasswords] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of UserPasswords
-- ----------------------------
SET IDENTITY_INSERT [dbo].[UserPasswords] ON
GO

INSERT INTO [dbo].[UserPasswords] ([Id], [UserId], [Password], [PasswordFormat], [PasswordSalt], [Status], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'1', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'hZzKSqIi21ytX5zD6eOl1HfXIFJp1sXz', N'2', N' ', N'1', N'SYSTEM', N'SYSTEM', N'2024-08-14 14:30:19.0000000', N'2024-08-14 14:30:22.0000000')
GO

INSERT INTO [dbo].[UserPasswords] ([Id], [UserId], [Password], [PasswordFormat], [PasswordSalt], [Status], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'3', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'hZzKSqIi21ytX5zD6eOl1HfXIFJp1sXz', N'2', N'', N'1', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'2024-08-15 17:04:38.4826463', N'2024-08-15 17:04:38.5019554')
GO

INSERT INTO [dbo].[UserPasswords] ([Id], [UserId], [Password], [PasswordFormat], [PasswordSalt], [Status], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'10003', N'9BA22FC4-FF59-4033-9FD1-310FB81A6192', N'hZzKSqIi21ytX5zD6eOl1HfXIFJp1sXz', N'2', N'', N'1', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'2024-08-15 17:04:38.4826463', N'2024-08-15 17:04:38.5019554')
GO

INSERT INTO [dbo].[UserPasswords] ([Id], [UserId], [Password], [PasswordFormat], [PasswordSalt], [Status], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'10004', N'cdba0cbb-6e1d-4dfa-8a8a-807f4dc2deb9', N'hZzKSqIi21ytX5zD6eOl1HfXIFJp1sXz', N'2', N'', N'1', N'cdba0cbb-6e1d-4dfa-8a8a-807f4dc2deb9', N'cdba0cbb-6e1d-4dfa-8a8a-807f4dc2deb9', N'2025-02-05 10:52:20.6910093', N'2025-02-05 10:52:20.6910783')
GO

SET IDENTITY_INSERT [dbo].[UserPasswords] OFF
GO


-- ----------------------------
-- Auto increment value for UserPasswords
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[UserPasswords]', RESEED, 10004)
GO

