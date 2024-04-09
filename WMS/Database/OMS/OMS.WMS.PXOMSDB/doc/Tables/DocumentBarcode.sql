CREATE TABLE [doc].[DocumentBarcode] (
    [DocumentId] UNIQUEIDENTIFIER NOT NULL,
    [BarcodeId]  UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_DocumentBarcode] PRIMARY KEY CLUSTERED ([DocumentId] ASC),
    CONSTRAINT [FK_DocumentBarcode_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_DocumentBarcode_Document] FOREIGN KEY ([DocumentId]) REFERENCES [doc].[Document] ([Id])
);

