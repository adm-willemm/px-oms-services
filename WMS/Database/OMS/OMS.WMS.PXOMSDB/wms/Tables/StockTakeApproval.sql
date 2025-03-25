CREATE TABLE [wms].[StockTakeApproval] (
    [ApprovalHeaderId]   UNIQUEIDENTIFIER NOT NULL,
    [ApprovalEvidenceId] UNIQUEIDENTIFIER NOT NULL,
    [StockTakeId]        UNIQUEIDENTIFIER DEFAULT (newsequentialid()) NOT NULL,
    CONSTRAINT [PK_StockTakeApproval] PRIMARY KEY CLUSTERED ([ApprovalHeaderId] ASC, [ApprovalEvidenceId] ASC, [StockTakeId] ASC),
    CONSTRAINT [FK_StockTakeApproval_StockTake] FOREIGN KEY ([StockTakeId]) REFERENCES [wms].[StockTake] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTakeApproval_ApprovalEvidenceId]
    ON [wms].[StockTakeApproval]([ApprovalEvidenceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTakeApproval_StockTakeId]
    ON [wms].[StockTakeApproval]([StockTakeId] ASC);

