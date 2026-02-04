INSERT INTO [dbo].[ScheduleTasks] ( [Name], [IntervalType], [Seconds], [Type], [Enabled], [IsRunning], [StopOnError], [ExecutionTime], [LastStartUtc], [LastEndUtc], [LastSuccessUtc], [CreatedBy], [LastModifiedBy], [Created], [Updated]) VALUES ( N'EBS-RCM Refresh Task', 0, 0, N'Acds.RevPayClient.Services.EbsRcm.EbsRcmTableRefreshTask, Acds.RevPayClient.Services', '0', '0', '0', '00:00:00.0000000', '2025-03-09 21:48:11.9637356', '2025-03-09 21:47:11.1711688', '2025-03-09 21:47:10.8806039', N'SYSTEM', N'SERVICE', '2025-03-08 17:35:35.0000000', '2025-03-08 17:35:40.0000000');


-- ----------------------------
-- Table structure for BillTypes
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[BillTypes]') AND type IN ('U'))
	DROP TABLE [dbo].[BillTypes]
GO

CREATE TABLE [dbo].[BillTypes] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [Type] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[BillTypes] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of BillTypes
-- ----------------------------
SET IDENTITY_INSERT [dbo].[BillTypes] ON
GO

INSERT INTO [dbo].[BillTypes] ([Id], [Type], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'1', N'WEBGUID', N'SYSTEM', N'SYSTEM', N'2025-03-09 22:48:12.8551533', N'2025-03-09 22:48:12.8551533')
GO

INSERT INTO [dbo].[BillTypes] ([Id], [Type], [CreatedBy], [LastModifiedBy], [Created], [Updated]) VALUES (N'2', N'CBS', N'SYSTEM', N'SYSTEM', N'2025-03-09 22:48:12.9023309', N'2025-03-09 22:48:12.9023309')
GO

INSERT INTO [dbo].[BillTypes] ([Id], [Type], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'3', N'LWC', N'SYSTEM', N'SYSTEM', N'2025-03-09 22:48:12.9473902', N'2025-03-09 22:48:12.9473902')
GO

INSERT INTO [dbo].[BillTypes] ([Id], [Type], [CreatedBy], [LastModifiedBy], [Created], [Updated] ) VALUES (N'4', N'LUC', N'SYSTEM', N'SYSTEM', N'2025-03-09 22:48:12.9934883', N'2025-03-09 22:48:12.9934883')
GO

INSERT INTO [dbo].[BillTypes] ([Id], [Type], [CreatedBy], [LastModifiedBy], [Created], [Updated]) VALUES (N'5', N'HARMONIZED', N'SYSTEM', N'SYSTEM', N'2025-03-09 22:48:13.0404440', N'2025-03-09 22:48:13.0404440')
GO

SET IDENTITY_INSERT [dbo].[BillTypes] OFF
GO


-- ----------------------------
-- Auto increment value for BillTypes
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[BillTypes]', RESEED, 5)
GO


-- ----------------------------
-- Table structure for Agencies
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Agencies]') AND type IN ('U'))
	DROP TABLE [dbo].[Agencies]
GO

CREATE TABLE [dbo].[Agencies] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [AgencyOrcFullName] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AgencyRef] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [FullName] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [HeadRef] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [OrcAgency] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Status] int  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Agencies] SET (LOCK_ESCALATION = TABLE)
GO



-- ----------------------------
-- Table structure for Revenues
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Revenues]') AND type IN ('U'))
	DROP TABLE [dbo].[Revenues]
GO

CREATE TABLE [dbo].[Revenues] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [AgencyHead] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RevCode] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RevName] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [OrcRev] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AgencyOrcRevName] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Revenues] SET (LOCK_ESCALATION = TABLE)
GO


