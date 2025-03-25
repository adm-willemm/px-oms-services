CREATE TABLE [wms].[StockTakeItem] (
    [Id]                    UNIQUEIDENTIFIER   CONSTRAINT [DF__StockTakeIte__Id__231F2AE2] DEFAULT (newsequentialid()) NOT NULL,
    [StockTakeId]           UNIQUEIDENTIFIER   NOT NULL,
    [InventoryId]           UNIQUEIDENTIFIER   NOT NULL,
    [StockLocationId]       UNIQUEIDENTIFIER   NOT NULL,
    [StockTakeItemStatusId] INT                NOT NULL,
    [QtyCounted]            INT                NOT NULL,
    [ExpectedQty]           INT                NOT NULL,
    [IsActive]              BIT                NOT NULL,
    [Created]               DATETIMEOFFSET (7) CONSTRAINT [DF__StockTake__Creat__24134F1B] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]             UNIQUEIDENTIFIER   NOT NULL,
    [Modified]              DATETIMEOFFSET (7) NULL,
    [ModifiedBy]            UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTakeItem] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTakeItem_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_StockTakeItem_StockTake] FOREIGN KEY ([StockTakeId]) REFERENCES [wms].[StockTake] ([Id]),
    CONSTRAINT [FK_StockTakeItem_StockTakeItemStatus] FOREIGN KEY ([StockTakeItemStatusId]) REFERENCES [wms].[StockTakeItemStatus] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTakeItem_StockTakeId]
    ON [wms].[StockTakeItem]([StockTakeId] ASC);

