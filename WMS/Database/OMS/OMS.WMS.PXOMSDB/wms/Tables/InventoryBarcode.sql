CREATE TABLE [wms].[InventoryBarcode] (
    [InventoryId] UNIQUEIDENTIFIER NOT NULL,
    [BarcodeId]   UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_InventoryBarcode_1] PRIMARY KEY CLUSTERED ([InventoryId] ASC),
    CONSTRAINT [FK_InventoryBarcode_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_InventoryBarcode_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_InventoryBarcode_BarcodeId]
    ON [wms].[InventoryBarcode]([BarcodeId] ASC);

