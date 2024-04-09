CREATE TABLE [wms].[StockTicketApprovalEvidence] (
    [Id]                          UNIQUEIDENTIFIER   CONSTRAINT [DF_StockTicketApprovalEvidence_Id] DEFAULT (newsequentialid()) NOT NULL,
    [StockTicketApprovalHeaderId] UNIQUEIDENTIFIER   NOT NULL,
    [ActionRequestUrl]            NVARCHAR (250)     NOT NULL,
    [PersonId]                    UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseId]                 UNIQUEIDENTIFIER   NOT NULL,
    [Note]                        NVARCHAR (250)     NOT NULL,
    [ApprovalEvidenceStatusId]    INT                NOT NULL,
    [IsDeleted]                   BIT                NOT NULL,
    [IsActive]                    BIT                NOT NULL,
    [Created]                     DATETIMEOFFSET (7) CONSTRAINT [DF_StockTicketApprovalEvidence_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]                  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicketApprovalEvidence_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTicketApprovalEvidence_ApprovalEvidenceStatus1] FOREIGN KEY ([ApprovalEvidenceStatusId]) REFERENCES [wrkflw].[ApprovalEvidenceStatus] ([Id]),
    CONSTRAINT [FK_StockTicketApprovalEvidence_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK_StockTicketApprovalEvidence_StockTicketApprovalHeader] FOREIGN KEY ([StockTicketApprovalHeaderId]) REFERENCES [wms].[StockTicketApprovalHeader] ([StockTicketApprovalHeaderId]),
    CONSTRAINT [FK_StockTicketApprovalEvidence_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);

