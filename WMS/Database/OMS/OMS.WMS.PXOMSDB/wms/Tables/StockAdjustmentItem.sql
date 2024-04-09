CREATE TABLE [wms].[StockAdjustmentItem] (
    [Id]                      UNIQUEIDENTIFIER   CONSTRAINT [DF_StockAdjustmentItem_Id] DEFAULT (newsequentialid()) NOT NULL,
    [StockAdjustmentHeaderId] UNIQUEIDENTIFIER   NOT NULL,
    [InventoryId]             UNIQUEIDENTIFIER   NOT NULL,
    [Quantity]                INT                NOT NULL,
    [Movement]                INT                NOT NULL,
    [IsActive]                BIT                NOT NULL,
    [Created]                 DATETIMEOFFSET (7) CONSTRAINT [DF_StockAdjustmentItem_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]               UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                DATETIMEOFFSET (7) NULL,
    [ModifiedBy]              UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockAdjustmentItem] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockAdjustmentItem_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_StockAdjustmentItem_StockAdjustmentHeader] FOREIGN KEY ([StockAdjustmentHeaderId]) REFERENCES [wms].[StockAdjustmentHeader] ([Id])
);

