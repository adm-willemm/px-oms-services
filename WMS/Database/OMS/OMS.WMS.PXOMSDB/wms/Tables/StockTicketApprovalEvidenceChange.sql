CREATE TABLE [wms].[StockTicketApprovalEvidenceChange] (
    [Id]                            INT                IDENTITY (1, 1) NOT NULL,
    [StockTicketApprovalEvidenceId] UNIQUEIDENTIFIER   NOT NULL,
    [ApprovalEvidenceStatusId]      INT                NOT NULL,
    [Note]                          NVARCHAR (250)     NOT NULL,
    [SortId]                        INT                NOT NULL,
    [IsDeleted]                     BIT                NOT NULL,
    [IsActive]                      BIT                NOT NULL,
    [Created]                       DATETIMEOFFSET (7) CONSTRAINT [DF_StockTicketApprovalEvidenceChange_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]                    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicketApprovalEvidenceChange] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTicketApprovalEvidenceChange_ApprovalEvidenceStatus] FOREIGN KEY ([ApprovalEvidenceStatusId]) REFERENCES [wrkflw].[ApprovalEvidenceStatus] ([Id]),
    CONSTRAINT [FK_StockTicketApprovalEvidenceChange_StockTicketApprovalEvidence] FOREIGN KEY ([StockTicketApprovalEvidenceId]) REFERENCES [wms].[StockTicketApprovalEvidence] ([Id])
);

