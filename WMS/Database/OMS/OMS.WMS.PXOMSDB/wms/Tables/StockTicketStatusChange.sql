CREATE TABLE [wms].[StockTicketStatusChange] (
    [Id]                  INT                IDENTITY (1, 1) NOT NULL,
    [StockTicketId]       UNIQUEIDENTIFIER   NOT NULL,
    [StockTicketStatusId] INT                NOT NULL,
    [SortId]              INT                NOT NULL,
    [IsDeleted]           BIT                NOT NULL,
    [IsActive]            BIT                NOT NULL,
    [Created]             DATETIMEOFFSET (7) CONSTRAINT [DF__StockTick__Creat__3A02903A] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           UNIQUEIDENTIFIER   NOT NULL,
    [Modified]            DATETIMEOFFSET (7) NULL,
    [ModifiedBy]          UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTicketStatusChange_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTicketStatusChange_StockTicket] FOREIGN KEY ([StockTicketId]) REFERENCES [wms].[StockTicket] ([Id]),
    CONSTRAINT [FK_StockTicketStatusChange_StockTicketStatus] FOREIGN KEY ([StockTicketStatusId]) REFERENCES [wms].[StockTicketStatus] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicketStatusChange_StockTicketId]
    ON [wms].[StockTicketStatusChange]([StockTicketId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTicketStatusChange_StockTicketStatusId]
    ON [wms].[StockTicketStatusChange]([StockTicketStatusId] ASC);

