/****** ----------------------------------------------------------------------******/
/****** Object:  Table [dbo].[AuditEntry]    Script Date: 15.10.2024 15:01:48 ******/
/****** ----------------------------------------------------------------------******/

USE [Audit_Entries]
GO


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AuditEntry](
    [ID] [bigint] IDENTITY(1,1) NOT NULL,
    [UniqueId] [nvarchar](50) NOT NULL,
    [Version] [int] NOT NULL,
    [Apikey_ID] [bigint] NOT NULL,
    [Created] [datetimeoffset](7) NOT NULL,
    [CreatedBy] [nvarchar](50) NOT NULL,
    [AuditData] [nvarchar](max) NOT NULL,
    CONSTRAINT [PK_AuditEntry] PRIMARY KEY CLUSTERED
(
[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
    GO

ALTER TABLE [dbo].[AuditEntry] ADD  CONSTRAINT [DF_AuditEntry_Version]  DEFAULT ((1)) FOR [Version]
    GO

ALTER TABLE [dbo].[AuditEntry] ADD  CONSTRAINT [DF_AuditEntry_Created]  DEFAULT (getdate()) FOR [Created]
    GO

ALTER TABLE [dbo].[AuditEntry] ADD  CONSTRAINT [DF_AuditEntry_CreatedBy]  DEFAULT (user_name()) FOR [CreatedBy]
    GO
