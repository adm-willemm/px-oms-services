CREATE TABLE [wms].[WarehouseBarcode] (
    [WarehouseId] UNIQUEIDENTIFIER NOT NULL,
    [BarcodeId]   UNIQUEIDENTIFIER NOT NULL,
    [ReferenceNo] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_WarehouseBarcode_1] PRIMARY KEY CLUSTERED ([WarehouseId] ASC, [BarcodeId] ASC),
    CONSTRAINT [FK_WarehouseBarcode_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_WarehouseBarcode_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_WarehouseBarcode_BarcodeId]
    ON [wms].[WarehouseBarcode]([BarcodeId] ASC);

