CREATE TABLE [wms].[WarehouseLocationBarcode] (
    [WarehouseLocationId] UNIQUEIDENTIFIER NOT NULL,
    [BarcodeId]           UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_WarehouseLocationBarcode_1] PRIMARY KEY CLUSTERED ([WarehouseLocationId] ASC),
    CONSTRAINT [FK_WarehouseLocationBarcode_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_WarehouseLocationBarcode_WarehouseLocation1] FOREIGN KEY ([WarehouseLocationId]) REFERENCES [wms].[WarehouseLocation] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_WarehouseLocationBarcode_BarcodeId]
    ON [wms].[WarehouseLocationBarcode]([BarcodeId] ASC);

