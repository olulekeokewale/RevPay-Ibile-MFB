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

 Date: 19/05/2025 05:16:41
*/


-- ----------------------------
-- Table structure for UserPasswordChangeRequests
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[UserPasswordChangeRequests]') AND type IN ('U'))
	DROP TABLE [dbo].[UserPasswordChangeRequests]
GO

CREATE TABLE [dbo].[UserPasswordChangeRequests] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [UserId] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [RequestTime] datetime2(7)  NOT NULL,
  [ExpireDateTime] datetime2(7)  NOT NULL,
  [RequestUrl] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Token] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RequestStatus] int  NOT NULL,
  [Status] int  NOT NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[UserPasswordChangeRequests] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for UserPasswordChangeRequests
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[UserPasswordChangeRequests]', RESEED, 50020)
GO

