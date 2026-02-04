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

 Date: 12/01/2025 07:16:14
*/


-- ----------------------------
-- Table structure for EmailAccounts
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[EmailAccounts]') AND type IN ('U'))
	DROP TABLE [dbo].[EmailAccounts]
GO

CREATE TABLE [dbo].[EmailAccounts] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [Email] nvarchar(2000) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [DisplayName] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Host] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Port] int  NOT NULL,
  [Username] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Password] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [EnableSsl] bit  NOT NULL,
  [PasswordFormat] int  NULL,
  [PasswordSalt] nvarchar(2000) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [UseDefaultCredentials] bit  NOT NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[EmailAccounts] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of EmailAccounts
-- ----------------------------
SET IDENTITY_INSERT [dbo].[EmailAccounts] ON
GO

INSERT INTO [dbo].[EmailAccounts] ([Id], [Email], [DisplayName], [Host], [Port], [Username], [Password], [EnableSsl], [PasswordFormat], [PasswordSalt], [UseDefaultCredentials], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'4', N'mailto:info@ibilemfb.com', N'Ibile MFB', N'https://app.sendgrid.com/guide/integrate', N'0', NULL, N'jmH4rS+spVGv$ag', N'1', NULL, N' ', N'0', N'2024-12-19 02:29:43.0000000', N'2024-12-19 02:29:46.0000000', N'SYSTEM', N'SYSTEM', 0x00000000000065D0)
GO

SET IDENTITY_INSERT [dbo].[EmailAccounts] OFF
GO


-- ----------------------------
-- Auto increment value for EmailAccounts
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[EmailAccounts]', RESEED, 2)
GO

