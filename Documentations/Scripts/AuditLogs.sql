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

 Date: 19/05/2025 05:23:22
*/


-- ----------------------------
-- Table structure for AuditLogs
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[AuditLogs]') AND type IN ('U'))
	DROP TABLE [dbo].[AuditLogs]
GO

CREATE TABLE [dbo].[AuditLogs] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [UserId] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [ActionName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [ControllerName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TenantId] bigint  NULL,
  [Activity] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [EntityName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [EntityId] bigint  NULL,
  [OldValue] nvarchar(max) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [NewValue] nvarchar(max) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [IpAddress] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[AuditLogs] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for AuditLogs
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[AuditLogs]', RESEED, 64020)
GO

