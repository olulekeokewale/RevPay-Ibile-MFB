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

 Date: 03/02/2025 17:24:55
*/


-- ----------------------------
-- Table structure for Applications
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Applications]') AND type IN ('U'))
	DROP TABLE [dbo].[Applications]
GO

CREATE TABLE [dbo].[Applications] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [TenantId] bigint  NOT NULL,
  [AplicationName] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Description] nvarchar(2500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [ApplicationCode] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BaseUrl] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Status] int  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Applications] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Applications
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Applications] ON
GO

INSERT INTO [dbo].[Applications] ([Id], [TenantId], [AplicationName], [Description], [ApplicationCode], [BaseUrl], [Status], [CreatedBy], [LastModifiedBy], [Created], [Updated], [RowVersion]) VALUES (N'1', N'1', N'RevPay Client', N'RevPay Client', N'REVPAY_C', N'http://localhost:5249/', N'1', N'SYSTEM', N'SYSTEM', N'2024-12-18 20:31:27.0000000', N'2024-12-18 20:31:31.0000000', 0x00000000000007D1)
GO

SET IDENTITY_INSERT [dbo].[Applications] OFF
GO


-- ----------------------------
-- Auto increment value for Applications
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Applications]', RESEED, 1)
GO

