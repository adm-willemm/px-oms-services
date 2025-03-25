CREATE TABLE [crm].[JobCard] (
    [Id]              UNIQUEIDENTIFIER   CONSTRAINT [DF__JobCard__Id__290D0E62] DEFAULT (newsequentialid()) NOT NULL,
    [CRMCaseId]       UNIQUEIDENTIFIER   NOT NULL,
    [JobCardTypeId]   INT                NOT NULL,
    [CurrentStatusId] INT                NOT NULL,
    [AssignedToId]    UNIQUEIDENTIFIER   NULL,
    [IsDeleted]       BIT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF__JobCard__Created__2A01329B] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_JobCard_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_JobCard_CRMCase] FOREIGN KEY ([CRMCaseId]) REFERENCES [crm].[CRMCase] ([Id]),
    CONSTRAINT [FK_JobCard_JobCardStatus] FOREIGN KEY ([CurrentStatusId]) REFERENCES [crm].[JobCardStatus] ([Id]),
    CONSTRAINT [FK_JobCard_JobCardType] FOREIGN KEY ([JobCardTypeId]) REFERENCES [crm].[JobCardType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_JobCard_AssignedToId]
    ON [crm].[JobCard]([AssignedToId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_JobCard_CurrentStatusId]
    ON [crm].[JobCard]([CurrentStatusId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_JobCard_JobCardTypeId]
    ON [crm].[JobCard]([JobCardTypeId] ASC);

