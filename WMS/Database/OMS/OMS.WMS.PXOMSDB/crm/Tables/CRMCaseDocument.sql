CREATE TABLE [crm].[CRMCaseDocument] (
    [CRMCaseId]   UNIQUEIDENTIFIER NOT NULL,
    [DocumentId]  UNIQUEIDENTIFIER NOT NULL,
    [ReferenceNo] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_CRMCaseDocument_1] PRIMARY KEY CLUSTERED ([CRMCaseId] ASC, [DocumentId] ASC),
    CONSTRAINT [FK_CRMCaseDocument_CRMCase] FOREIGN KEY ([CRMCaseId]) REFERENCES [crm].[CRMCase] ([Id]),
    CONSTRAINT [FK_CRMCaseDocument_Document] FOREIGN KEY ([DocumentId]) REFERENCES [doc].[Document] ([Id])
);

