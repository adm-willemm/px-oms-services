CREATE TABLE [wms].[CompositeProduct] (
    [ParentProductId] UNIQUEIDENTIFIER NOT NULL,
    [ChildProductId]  UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY CLUSTERED ([ParentProductId] ASC, [ChildProductId] ASC),
    CONSTRAINT [FK__Composite__Child__39A4FF8C] FOREIGN KEY ([ChildProductId]) REFERENCES [wms].[Product] ([Id]),
    CONSTRAINT [FK__Composite__Paren__38B0DB53] FOREIGN KEY ([ParentProductId]) REFERENCES [wms].[Product] ([Id])
);

