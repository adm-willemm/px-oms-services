CREATE TABLE [wms].[CompositeInventory] (
    [ParentInventoryId] UNIQUEIDENTIFIER NOT NULL,
    [ChildInventoryId]  UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY CLUSTERED ([ParentInventoryId] ASC, [ChildInventoryId] ASC),
    CONSTRAINT [FK__Composite__Child__35D46EA8] FOREIGN KEY ([ChildInventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK__Composite__Paren__34E04A6F] FOREIGN KEY ([ParentInventoryId]) REFERENCES [wms].[Inventory] ([Id])
);

