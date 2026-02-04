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

 Date: 03/02/2025 07:53:24
*/


-- ----------------------------
-- Table structure for BranchUsers
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[BranchUsers]') AND type IN ('U'))
	DROP TABLE [dbo].[BranchUsers]
GO

CREATE TABLE [dbo].[BranchUsers] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [BranchId] bigint  NULL,
  [UserId] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TellerId] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TellerLimit] decimal(18,2) DEFAULT 0.0 NULL,
  [Status] int  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RowVersion] timestamp  NOT NULL
)
GO

ALTER TABLE [dbo].[BranchUsers] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of BranchUsers
-- ----------------------------
SET IDENTITY_INSERT [dbo].[BranchUsers] ON
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'1', N'1', N'D9CB008F-07AC-444D-836C-F5EE107B9F2B', N'10080026', N'10000.00', N'1', N'2024-08-16 04:32:06.0000000', N'2024-08-16 04:32:09.0000000', N'SYSTEM', N'SYSTEM', 0x000000000001FC07)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'2', N'1', N'78d321c2-1a62-4121-999d-482f35add3c6', N'1', N'0.00', N'1', N'2025-01-12 06:17:43.1521489', N'2025-01-12 06:17:43.1521489', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBDD)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'3', N'1', N'f711d07f-9034-4d98-b107-f8d368044814', N'', N'0.00', N'1', N'2025-01-12 06:31:29.3975164', N'2025-01-12 06:31:29.3975164', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBDE)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'4', N'1', N'52dfbd6e-f37f-4bb9-ba66-6ed468776ace', N'111111', N'0.00', N'1', N'2025-01-12 06:35:19.5918714', N'2025-01-12 06:35:19.5918714', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBDF)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'11', N'1', N'4ece8aa9-297a-4e59-9bd7-4a05ca5f050f', N'111119', N'0.00', N'1', N'2025-01-12 07:01:32.7287824', N'2025-01-12 07:01:32.7287824', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE0)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'12', N'1', N'1547c0d2-e8b0-4c31-b662-d66b9c05eaef', N'111120', N'0.00', N'1', N'2025-01-12 07:18:32.6555372', N'2025-01-12 07:18:32.6555372', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE1)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'18', N'1', N'c5ae44fb-1170-4b03-976b-ae9f753222a8', N'', N'0.00', N'1', N'2025-01-12 13:06:07.1642141', N'2025-01-12 13:06:07.1642141', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE2)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'19', N'1', N'090052bc-b247-48a0-954d-12a128f3773f', N'', N'0.00', N'1', N'2025-01-12 13:09:07.9396683', N'2025-01-12 13:09:07.9396683', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE3)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'20', N'1', N'3791a276-07ca-4831-b132-44bf27e6ad09', N'', N'0.00', N'1', N'2025-01-12 13:11:27.0533395', N'2025-01-12 13:11:27.0533395', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE4)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'24', N'1', N'334ca5b3-7c8d-4fd5-9fbc-71d9247979dd', N'', N'0.00', N'1', N'2025-01-12 13:41:52.1735760', N'2025-01-12 13:41:52.1735760', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE5)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'25', N'1', N'717d87da-ca29-4af3-a843-db17d789a78d', N'', N'0.00', N'1', N'2025-01-12 13:44:23.8996751', N'2025-01-12 13:44:23.8996751', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE6)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'5', N'1', N'35c6cae4-0291-4222-b61f-53316ff3fadc', N'111112', N'0.00', N'1', N'2025-01-12 06:39:52.7054895', N'2025-01-12 06:39:52.7054895', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE7)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'6', N'1', N'27da60e6-ad63-4796-94c6-8cf8068d5661', N'111113', N'0.00', N'1', N'2025-01-12 06:42:11.3307998', N'2025-01-12 06:42:11.3307998', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE8)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'7', N'1', N'3065f120-a7fd-408c-a353-db9be8709c4d', N'111114', N'0.00', N'1', N'2025-01-12 06:46:47.0872710', N'2025-01-12 06:46:47.0872710', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBE9)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'8', N'1', N'9fed842a-2d68-46b4-98c6-e24a99da7ca1', N'111115', N'0.00', N'1', N'2025-01-12 06:49:21.7193077', N'2025-01-12 06:49:21.7193077', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBEA)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'9', N'1', N'bbe3538c-0e0d-4cbb-b0e1-a2b4e57a2282', N'111116', N'0.00', N'1', N'2025-01-12 06:51:16.3434088', N'2025-01-12 06:51:16.3434088', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBEB)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'10', N'1', N'99cd90cb-6c4f-47f0-be0d-8af7d0da34a3', N'111117', N'0.00', N'1', N'2025-01-12 06:53:06.4047773', N'2025-01-12 06:53:06.4047773', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBEC)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'13', N'1', N'174d938b-1874-48d8-ae47-0bbf5b2713b3', N'111121', N'0.00', N'1', N'2025-01-12 07:22:17.8347569', N'2025-01-12 07:22:17.8347569', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBED)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'14', N'1', N'd7f5413f-9195-46fa-819f-6724b70f2aa3', N'111122', N'0.00', N'1', N'2025-01-12 07:24:44.8799709', N'2025-01-12 07:24:44.8799709', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBEE)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'15', N'1', N'a7cff6f2-9b56-428a-a31b-b8ecb758a6bd', N'111123', N'0.00', N'1', N'2025-01-12 07:26:13.5816761', N'2025-01-12 07:26:13.5816761', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBEF)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'16', N'1', N'0e8d652e-7d8b-4f64-b39c-4a05f3349769', N'111124', N'0.00', N'1', N'2025-01-12 07:27:43.0847092', N'2025-01-12 07:27:43.0847092', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBF0)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'17', N'1', N'9eff05c5-4095-48c7-a749-7760870b1bf3', N'111127', N'0.00', N'1', N'2025-01-12 07:29:56.9391507', N'2025-01-12 07:29:56.9391507', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBF1)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'21', N'1', N'25d6130c-14b3-4c01-a98f-98a6e410f4e9', N'', N'0.00', N'1', N'2025-01-12 13:33:13.3465793', N'2025-01-12 13:33:13.3465793', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBF2)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'22', N'1', N'b5eb2f21-5e5b-4a5d-8c12-95307c82a72d', N'', N'0.00', N'1', N'2025-01-12 13:34:24.0882347', N'2025-01-12 13:34:24.0882347', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBF3)
GO

INSERT INTO [dbo].[BranchUsers] ([Id], [BranchId], [UserId], [TellerId], [TellerLimit], [Status], [Created], [Updated], [CreatedBy], [LastModifiedBy], [RowVersion]) VALUES (N'23', N'1', N'dbcdc145-4b83-442a-8883-c484d28d4251', N'', N'0.00', N'1', N'2025-01-12 13:38:28.4969645', N'2025-01-12 13:38:28.4969645', N'3E25895E-DAFE-4B45-A506-79A021103ABD', N'3E25895E-DAFE-4B45-A506-79A021103ABD', 0x000000000001FBF4)
GO

SET IDENTITY_INSERT [dbo].[BranchUsers] OFF
GO


-- ----------------------------
-- Auto increment value for BranchUsers
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[BranchUsers]', RESEED, 25)
GO

