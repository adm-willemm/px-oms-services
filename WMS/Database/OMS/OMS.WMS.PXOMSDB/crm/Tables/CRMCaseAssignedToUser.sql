CREATE TABLE [crm].[CRMCaseAssignedToUser] (
    [CRMCaseId] UNIQUEIDENTIFIER NOT NULL,
    [PersonId]  UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_CRMCaseAssignedToUser_1] PRIMARY KEY CLUSTERED ([CRMCaseId] ASC),
    CONSTRAINT [FK_CRMCaseAssignedToUser_CRMCase] FOREIGN KEY ([CRMCaseId]) REFERENCES [crm].[CRMCase] ([Id]),
    CONSTRAINT [FK_CRMCaseAssignedToUser_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id])
);

