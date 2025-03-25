CREATE TABLE [crm].[CompanyStatusChange] (
    [Id]              INT                IDENTITY (1, 1) NOT NULL,
    [CompanyId]       UNIQUEIDENTIFIER   NOT NULL,
    [CompanyStatusId] INT                NOT NULL,
    [SortId]          INT                NOT NULL,
    [IsDeleted]       BIT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyStatusChange_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyStatusChange] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CompanyStatusChange_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_CompanyStatusChange_CompanyStatus] FOREIGN KEY ([CompanyStatusId]) REFERENCES [crm].[CompanyStatus] ([Id])
);

