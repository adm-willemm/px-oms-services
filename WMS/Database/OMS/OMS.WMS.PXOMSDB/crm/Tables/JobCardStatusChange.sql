CREATE TABLE [crm].[JobCardStatusChange] (
    [Id]              INT                IDENTITY (1, 1) NOT NULL,
    [JobCardId]       UNIQUEIDENTIFIER   NOT NULL,
    [JobCardStatusId] INT                NOT NULL,
    [SortId]          INT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF__JobCardSt__Creat__02B25B50] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_JobCardStatusChange_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_JobCardStatusChange_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_JobCardStatusChange_JobCardStatus] FOREIGN KEY ([JobCardStatusId]) REFERENCES [crm].[JobCardStatus] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_JobCardStatusChange_JobCardId]
    ON [crm].[JobCardStatusChange]([JobCardId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_JobCardStatusChange_JobCardStatusId]
    ON [crm].[JobCardStatusChange]([JobCardStatusId] ASC);

