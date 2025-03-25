CREATE TABLE [wms].[JobCardApproval] (
    [ApprovalHeaderId]   UNIQUEIDENTIFIER NOT NULL,
    [ApprovalEvidenceId] UNIQUEIDENTIFIER NOT NULL,
    [JobCardId]          UNIQUEIDENTIFIER DEFAULT (newsequentialid()) NOT NULL,
    CONSTRAINT [PK_JobCardApproval] PRIMARY KEY CLUSTERED ([ApprovalHeaderId] ASC, [ApprovalEvidenceId] ASC, [JobCardId] ASC),
    CONSTRAINT [FK_JobCardApproval_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_JobCardApproval_JobCardApprovalHeader] FOREIGN KEY ([ApprovalHeaderId]) REFERENCES [wms].[JobCardApprovalHeader] ([ApprovalHeaderId])
);


GO
CREATE NONCLUSTERED INDEX [IX_JobCardApproval_ApprovalEvidenceId]
    ON [wms].[JobCardApproval]([ApprovalEvidenceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_JobCardApproval_JobCardId]
    ON [wms].[JobCardApproval]([JobCardId] ASC);

