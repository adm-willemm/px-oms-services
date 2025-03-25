CREATE TABLE [wms].[Inventory] (
    [Id]                  UNIQUEIDENTIFIER   CONSTRAINT [DF__Inventory__Id__28D80438] DEFAULT (newsequentialid()) NOT NULL,
    [ParentId]            UNIQUEIDENTIFIER   NULL,
    [WarehouseId]         UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseLocationId] UNIQUEIDENTIFIER   NOT NULL,
    [ProductId]           UNIQUEIDENTIFIER   NOT NULL,
    [IsComposite]         BIT                CONSTRAINT [DF_Inventory_IsComposite] DEFAULT ((0)) NOT NULL,
    [UOMId]               INT                NOT NULL,
    [InventoryStatusId]   INT                NOT NULL,
    [SerialNumber]        NVARCHAR (150)     NOT NULL,
    [DatePurchased]       DATETIMEOFFSET (7) NULL,
    [PONumber]            NVARCHAR (50)      NULL,
    [InvoiceNumber]       NVARCHAR (50)      CONSTRAINT [DF_Inventory_InvoiceNumber] DEFAULT ('') NOT NULL,
    [InvoiceAmount]       FLOAT (53)         CONSTRAINT [DF_Inventory_InvoiceAmount] DEFAULT ((0.00)) NOT NULL,
    [UnitPrice]           FLOAT (53)         CONSTRAINT [DF_Inventory_UnitPrice] DEFAULT ((0.00)) NOT NULL,
    [QtyOnHand]           INT                CONSTRAINT [DF__Inventory__QtyOn__29CC2871] DEFAULT ((1)) NOT NULL,
    [Notes]               NCHAR (250)        NULL,
    [Extended1]           NVARCHAR (200)     NULL,
    [Extended2]           NVARCHAR (200)     NULL,
    [Extended3]           NVARCHAR (200)     NULL,
    [MinStockLevel]       INT                CONSTRAINT [DF__Inventory__MinSt__2AC04CAA] DEFAULT ((1)) NOT NULL,
    [MaxStockLevel]       INT                CONSTRAINT [DF__Inventory__MaxSt__2BB470E3] DEFAULT ((0)) NOT NULL,
    [ReOrderLevel]        INT                CONSTRAINT [DF__Inventory__ReOrd__2CA8951C] DEFAULT ((1)) NOT NULL,
    [IsDiscontinued]      BIT                NOT NULL,
    [IsDeleted]           BIT                NOT NULL,
    [IsActive]            BIT                NOT NULL,
    [Created]             DATETIMEOFFSET (7) CONSTRAINT [DF__Inventory__Creat__2D9CB955] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           UNIQUEIDENTIFIER   NOT NULL,
    [Modified]            DATETIMEOFFSET (7) NULL,
    [ModifiedBy]          UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Inventory] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Inventory_Inventory] FOREIGN KEY ([ParentId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_Inventory_InventoryStatus] FOREIGN KEY ([InventoryStatusId]) REFERENCES [wms].[InventoryStatus] ([Id]),
    CONSTRAINT [FK_Inventory_Product] FOREIGN KEY ([ProductId]) REFERENCES [wms].[Product] ([Id]),
    CONSTRAINT [FK_Inventory_UOM] FOREIGN KEY ([UOMId]) REFERENCES [wms].[UOM] ([Id]),
    CONSTRAINT [FK_Inventory_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id]),
    CONSTRAINT [FK_Inventory_WarehouseLocation] FOREIGN KEY ([WarehouseLocationId]) REFERENCES [wms].[WarehouseLocation] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Inventory_InventoryStatusId]
    ON [wms].[Inventory]([InventoryStatusId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Inventory_ProductId]
    ON [wms].[Inventory]([ProductId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Inventory_UOMId]
    ON [wms].[Inventory]([UOMId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Inventory_WarehouseId]
    ON [wms].[Inventory]([WarehouseId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Inventory_WarehouseLocationId]
    ON [wms].[Inventory]([WarehouseLocationId] ASC);

