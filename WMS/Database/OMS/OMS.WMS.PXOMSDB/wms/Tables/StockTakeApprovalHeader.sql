CREATE TABLE [wms].[StockTakeApprovalHeader] (
    [ApprovalHeaderId]  UNIQUEIDENTIFIER   NOT NULL,
    [StockTicketTypeId] INT                NOT NULL,
    [IsActive]          BIT                NOT NULL,
    [Created]           DATETIMEOFFSET (7) CONSTRAINT [DF_StockTakeApprovalHeader_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]         UNIQUEIDENTIFIER   NOT NULL,
    [Modified]          DATETIMEOFFSET (7) NULL,
    [ModifiedBy]        UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTakeApprovalHeader] PRIMARY KEY CLUSTERED ([ApprovalHeaderId] ASC)
);

