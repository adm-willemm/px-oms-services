CREATE TABLE [media].[InventoryPhoto] (
    [InventoryId] UNIQUEIDENTIFIER NOT NULL,
    [PhotoId]     UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_InventoryPhoto] PRIMARY KEY CLUSTERED ([InventoryId] ASC, [PhotoId] ASC),
    CONSTRAINT [FK_InventoryPhoto_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_InventoryPhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id])
);

