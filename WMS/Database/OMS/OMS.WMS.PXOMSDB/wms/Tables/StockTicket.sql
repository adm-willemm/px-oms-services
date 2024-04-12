CREATE TABLE [wms].[StockTicket] (
    [Id]                  UNIQUEIDENTIFIER   CONSTRAINT [DF__StockTicket__Id__0777106D] DEFAULT (newsequentialid()) NOT NULL,
    [StockTicketTypeId]   INT                NOT NULL,
    [StockTicketStatusId] INT                NOT NULL,
    [FromWarehouseId]     UNIQUEIDENTIFIER   NOT NULL,
    [ToWarehouseId]       UNIQUEIDENTIFIER   NOT NULL,
    [Description]         NVARCHAR (150)     NULL,
    [TrackingNo]          NVARCHAR (100)     NULL,
    [TicketNo]            NVARCHAR (150)     NULL,
    [HashId]              NVARCHAR (50)      NULL,
    [Notes]               NVARCHAR (250)     CONSTRAINT [DF__StockTick__Notes__086B34A6] DEFAULT ('') NULL,
    [ParentId]            UNIQUEIDENTIFIER   NULL,
    [IsDeleted]           BIT                CONSTRAINT [DF_StockTicket_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]            BIT                CONSTRAINT [DF_StockTicket_IsActive] DEFAULT ((1)) NOT NULL,
    [Created]             DATETIMEOFFSET (7) CONSTRAINT [DF__StockTick__Creat__095F58DF] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           UNIQUEIDENTIFIER   NOT NULL,
    [Modified]            DATETIMEOFFSET (7) NULL,
    [ModifiedBy]          UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicket] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTicket_FromWarehouse] FOREIGN KEY ([FromWarehouseId]) REFERENCES [wms].[Warehouse] ([Id]),
    CONSTRAINT [FK_StockTicket_StockTicket] FOREIGN KEY ([ParentId]) REFERENCES [wms].[StockTicket] ([Id]),
    CONSTRAINT [FK_StockTicket_StockTicketStatus] FOREIGN KEY ([StockTicketStatusId]) REFERENCES [wms].[StockTicketStatus] ([Id]),
    CONSTRAINT [FK_StockTicket_StockTicketType] FOREIGN KEY ([StockTicketTypeId]) REFERENCES [wms].[StockTicketType] ([Id]),
    CONSTRAINT [FK_StockTicket_ToWarehouse] FOREIGN KEY ([ToWarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicket_FromWarehouseId]
    ON [wms].[StockTicket]([FromWarehouseId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicket_StockTicketStatusId]
    ON [wms].[StockTicket]([StockTicketStatusId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicket_StockTicketTypeId]
    ON [wms].[StockTicket]([StockTicketTypeId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicket_ToWarehouseId]
    ON [wms].[StockTicket]([ToWarehouseId] ASC);

