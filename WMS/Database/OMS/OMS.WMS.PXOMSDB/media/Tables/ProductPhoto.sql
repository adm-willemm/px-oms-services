CREATE TABLE [media].[ProductPhoto] (
    [ProductId] UNIQUEIDENTIFIER NOT NULL,
    [PhotoId]   UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_ProductPhoto] PRIMARY KEY CLUSTERED ([ProductId] ASC, [PhotoId] ASC),
    CONSTRAINT [FK_ProductPhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id]),
    CONSTRAINT [FK_ProductPhoto_Product] FOREIGN KEY ([ProductId]) REFERENCES [wms].[Product] ([Id])
);

