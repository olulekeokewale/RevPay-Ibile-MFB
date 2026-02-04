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

 Date: 12/01/2025 05:59:42
*/


-- ----------------------------
-- Table structure for Roles
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Roles]') AND type IN ('U'))
	DROP TABLE [dbo].[Roles]
GO

CREATE TABLE [dbo].[Roles] (
  [Id] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [IsSystemRole] bit  NOT NULL,
  [RoleName] nvarchar(1000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AreaName] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Description] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Active] bit  NOT NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Roles] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Roles
-- ----------------------------
INSERT INTO [dbo].[Roles] ([Id], [IsSystemRole], [RoleName], [AreaName], [Description], [Active], [CreatedBy], [LastModifiedBy], [Created], [Updated], [RowVersion]) VALUES (N'907ED6BF-8344-4F81-8896-87EBF41DB90D', N'1', N'SYSTEM ADMIN', N'Admin', N'System Administrator', N'1', N'SYSTEM', N'SYSTEM', N'2024-08-13 14:34:17.0000000', N'2024-08-13 14:34:21.0000000', 0x0000000000000827)
GO

INSERT INTO [dbo].[Roles] ([Id], [IsSystemRole], [RoleName], [AreaName], [Description], [Active], [CreatedBy], [LastModifiedBy], [Created], [Updated], [RowVersion]) VALUES (N'AA2AF721-2F92-445F-A96B-F3D25F5931E8AC', N'0', N'TELLER', N'Teller', N'Operations Teller', N'1', N'SYSTEM', N'SYSTEM', N'2024-08-13 14:36:31.0000000', N'2024-08-13 14:36:39.0000000', 0x0000000000000828)
GO

INSERT INTO [dbo].[Roles] ([Id], [IsSystemRole], [RoleName], [AreaName], [Description], [Active], [CreatedBy], [LastModifiedBy], [Created], [Updated], [RowVersion]) VALUES (N'95C6AB08-6854-4453-B0AD-69B2DA465402', N'0', N'AUTHORISER', N'Supervisor', N'Operations Authorizer', N'1', N'SYSTEM', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'2024-08-13 14:38:26.0000000', N'2024-11-28 22:13:24.2351943', 0x0000000000000829)
GO

