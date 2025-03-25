CREATE TABLE [media].[BarcodePhoto] (
    [BarcodeId] UNIQUEIDENTIFIER NOT NULL,
    [PhotoId]   UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_BarcodePhoto] PRIMARY KEY CLUSTERED ([BarcodeId] ASC, [PhotoId] ASC),
    CONSTRAINT [FK_BarcodePhoto_Barcode] FOREIGN KEY ([BarcodeId]) REFERENCES [wms].[Barcode] ([Id]),
    CONSTRAINT [FK_BarcodePhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id])
);

