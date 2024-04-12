CREATE TABLE [wms].[PersonWarehouseAccess] (
    [PersonId]    UNIQUEIDENTIFIER NOT NULL,
    [WarehouseId] UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY CLUSTERED ([PersonId] ASC, [WarehouseId] ASC),
    FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);

