CREATE TABLE [wms].[StockTransaction] (
    [Id]            UNIQUEIDENTIFIER   CONSTRAINT [DF__StockTransac__Id__3EC74557] DEFAULT (newsequentialid()) NOT NULL,
    [StockTicketId] UNIQUEIDENTIFIER   NOT NULL,
    [WareHouseId]   UNIQUEIDENTIFIER   NOT NULL,
    [InventoryId]   UNIQUEIDENTIFIER   NOT NULL,
    [Quantity]      INT                NOT NULL,
    [Movement]      INT                NOT NULL,
    [IsDeleted]     BIT                NOT NULL,
    [IsActive]      BIT                NOT NULL,
    [Created]       DATETIMEOFFSET (7) CONSTRAINT [DF__StockTran__Creat__3FBB6990] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTransaction] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTransaction_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_StockTransaction_StockTicket] FOREIGN KEY ([StockTicketId]) REFERENCES [wms].[StockTicket] ([Id]),
    CONSTRAINT [FK_StockTransaction_Warehouse] FOREIGN KEY ([WareHouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTransaction_StockTicketId]
    ON [wms].[StockTransaction]([StockTicketId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTransaction_WareHouseId]
    ON [wms].[StockTransaction]([WareHouseId] ASC);

