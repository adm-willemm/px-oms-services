CREATE TABLE [crm].[CRMCaseStatusChange] (
    [Id]               INT                IDENTITY (1, 1) NOT NULL,
    [CRMCaseId]        UNIQUEIDENTIFIER   NOT NULL,
    [CRMCaseStatusId]  INT                NOT NULL,
    [AssignedToUserId] UNIQUEIDENTIFIER   NULL,
    [Comment]          NVARCHAR (150)     NULL,
    [SortId]           INT                NOT NULL,
    [IsDeleted]        BIT                NOT NULL,
    [IsActive]         BIT                NOT NULL,
    [Created]          DATETIMEOFFSET (7) CONSTRAINT [DF_CRMCaseStatusChange_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        UNIQUEIDENTIFIER   NOT NULL,
    [Modified]         DATETIMEOFFSET (7) NULL,
    [ModifiedBy]       UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CRMCaseStatusChange_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CRMCaseStatusChange_CRMCase] FOREIGN KEY ([CRMCaseId]) REFERENCES [crm].[CRMCase] ([Id]),
    CONSTRAINT [FK_CRMCaseStatusChange_CRMCaseStatus] FOREIGN KEY ([CRMCaseStatusId]) REFERENCES [crm].[CRMCaseStatus] ([Id]),
    CONSTRAINT [FK_CRMCaseStatusChange_Person] FOREIGN KEY ([AssignedToUserId]) REFERENCES [crm].[Person] ([Id])
);

