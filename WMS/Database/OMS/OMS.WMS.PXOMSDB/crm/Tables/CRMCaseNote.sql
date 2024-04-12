CREATE TABLE [crm].[CRMCaseNote] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF_CRMCaseNote_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CRMCaseId]   UNIQUEIDENTIFIER   NOT NULL,
    [Description] NVARCHAR (150)     NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_CRMCaseNote_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CRMCaseNote] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CRMCaseNote_CRMCase] FOREIGN KEY ([CRMCaseId]) REFERENCES [crm].[CRMCase] ([Id])
);

