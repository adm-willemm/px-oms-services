CREATE TABLE [media].[StockTicketPhoto] (
    [StockTicketId] UNIQUEIDENTIFIER NOT NULL,
    [PhotoId]       UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_StockTicketPhoto] PRIMARY KEY CLUSTERED ([StockTicketId] ASC, [PhotoId] ASC),
    CONSTRAINT [FK_StockTicketPhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id]),
    CONSTRAINT [FK_StockTicketPhoto_StockTicket] FOREIGN KEY ([StockTicketId]) REFERENCES [wms].[StockTicket] ([Id])
);

