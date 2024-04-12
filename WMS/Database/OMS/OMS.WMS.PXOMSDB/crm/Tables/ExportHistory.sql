CREATE TABLE [crm].[ExportHistory] (
    [Id]         NUMERIC (18)     IDENTITY (1, 1) NOT NULL,
    [CompanyId]  UNIQUEIDENTIFIER NOT NULL,
    [Modified]   DATETIME         NULL,
    [ModifiedBy] UNIQUEIDENTIFIER NULL,
    [Created]    DATETIME         NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_ExportHistory] PRIMARY KEY CLUSTERED ([Id] ASC)
);

