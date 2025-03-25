CREATE TABLE [wms].[ProductBarcode] (
    [ProductId] UNIQUEIDENTIFIER NOT NULL,
    [BarcodeId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_ProductBarcode] PRIMARY KEY CLUSTERED ([ProductId] ASC, [BarcodeId] ASC),
    CONSTRAINT [FK_ProductBarcode_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_ProductBarcode_Product] FOREIGN KEY ([ProductId]) REFERENCES [wms].[Product] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_ProductBarcode_BarcodeId]
    ON [wms].[ProductBarcode]([BarcodeId] ASC);

