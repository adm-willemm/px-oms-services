CREATE TABLE [wms].[StockAdjustmentHeader] (
    [Id]                      UNIQUEIDENTIFIER   CONSTRAINT [DF_StockAdjustmentHeader_Id] DEFAULT (newsequentialid()) NOT NULL,
    [WarehouseId]             UNIQUEIDENTIFIER   NOT NULL,
    [StockAdjustmentReasonId] INT                NOT NULL,
    [IsActive]                BIT                NOT NULL,
    [Created]                 DATETIMEOFFSET (7) CONSTRAINT [DF_StockAdjustmentHeader_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]               UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                DATETIMEOFFSET (7) NULL,
    [ModifiedBy]              UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockAdjustmentHeader] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockAdjustmentHeader_StockAdjustmentReason] FOREIGN KEY ([StockAdjustmentReasonId]) REFERENCES [wms].[StockAdjustmentReason] ([Id])
);

