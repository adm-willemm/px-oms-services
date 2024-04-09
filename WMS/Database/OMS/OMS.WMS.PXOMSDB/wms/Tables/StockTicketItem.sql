CREATE TABLE [wms].[StockTicketItem] (
    [Id]                      UNIQUEIDENTIFIER   CONSTRAINT [DF__StockTicketI__Id__51DA19CB] DEFAULT (newsequentialid()) NOT NULL,
    [StockTicketId]           UNIQUEIDENTIFIER   NOT NULL,
    [StockTicketItemStatusId] INT                NULL,
    [InventoryId]             UNIQUEIDENTIFIER   NOT NULL,
    [SerialNumber]            NVARCHAR (150)     CONSTRAINT [DF_StockTicketItem_SerialNumber] DEFAULT ('') NULL,
    [Barcode]                 NVARCHAR (250)     CONSTRAINT [DF_StockTicketItem_SerialNumber1] DEFAULT ('') NULL,
    [Quantity]                INT                NOT NULL,
    [Notes]                   NVARCHAR (250)     CONSTRAINT [DF__StockTick__Notes__52CE3E04] DEFAULT ('') NULL,
    [IsDeleted]               BIT                CONSTRAINT [DF_StockTicketItem_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]                BIT                CONSTRAINT [DF_StockTicketItem_IsActive] DEFAULT ((1)) NOT NULL,
    [Created]                 DATETIMEOFFSET (7) CONSTRAINT [DF__StockTick__Creat__53C2623D] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]               UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                DATETIMEOFFSET (7) NULL,
    [ModifiedBy]              UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicketItem] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTicketItem_Inventory] FOREIGN KEY ([InventoryId]) REFERENCES [wms].[Inventory] ([Id]),
    CONSTRAINT [FK_StockTicketItem_StockTicket] FOREIGN KEY ([StockTicketId]) REFERENCES [wms].[StockTicket] ([Id]),
    CONSTRAINT [FK_StockTicketItem_StockTicketItemStatus] FOREIGN KEY ([StockTicketItemStatusId]) REFERENCES [wms].[StockTicketItemStatus] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicketItem_InventoryId]
    ON [wms].[StockTicketItem]([InventoryId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicketItem_StockTicketId]
    ON [wms].[StockTicketItem]([StockTicketId] ASC);

