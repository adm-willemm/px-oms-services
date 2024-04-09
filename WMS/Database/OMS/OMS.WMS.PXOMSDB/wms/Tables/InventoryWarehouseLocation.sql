CREATE TABLE [wms].[InventoryWarehouseLocation] (
    [InventoryId]         UNIQUEIDENTIFIER NOT NULL,
    [WarehouseLocationId] UNIQUEIDENTIFIER NOT NULL,
    [Qty]                 INT              NOT NULL,
    CONSTRAINT [PK_InventoryWarehouseLocation] PRIMARY KEY CLUSTERED ([InventoryId] ASC, [WarehouseLocationId] ASC),
    CONSTRAINT [FK_InventoryWarehouseLocation_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_InventoryWarehouseLocation_WarehouseLocation] FOREIGN KEY ([WarehouseLocationId]) REFERENCES [wms].[WarehouseLocation] ([Id])
);

