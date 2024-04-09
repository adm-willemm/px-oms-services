CREATE TABLE [wms].[StockTicketApprovalHeader] (
    [StockTicketApprovalHeaderId] UNIQUEIDENTIFIER   CONSTRAINT [DF_StockTicketApprovalHeader_StockTicketApprovalHeaderId] DEFAULT (newsequentialid()) NOT NULL,
    [ApprovalId]                  UNIQUEIDENTIFIER   NOT NULL,
    [StockTicketId]               UNIQUEIDENTIFIER   CONSTRAINT [DF_StockTicketApprovalHeader_StockTicketId] DEFAULT (newsequentialid()) NOT NULL,
    [IsDeleted]                   BIT                NOT NULL,
    [IsActive]                    BIT                NOT NULL,
    [Created]                     DATETIMEOFFSET (7) CONSTRAINT [DF_StockTicketApprovalHeader_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]                  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicketApprovalHeader_1] PRIMARY KEY CLUSTERED ([StockTicketApprovalHeaderId] ASC),
    CONSTRAINT [FK_StockTicketApprovalHeader_Approval] FOREIGN KEY ([ApprovalId]) REFERENCES [wrkflw].[Approval] ([Id])
);

