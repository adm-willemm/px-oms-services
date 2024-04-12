CREATE TABLE [wms].[JobCardStockTicket] (
    [JobCardId]     UNIQUEIDENTIFIER NOT NULL,
    [StockTicketId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_JobCardStockTicket] PRIMARY KEY CLUSTERED ([JobCardId] ASC, [StockTicketId] ASC),
    CONSTRAINT [FK_JobCardStockTicket_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_JobCardStockTicket_StockTicket] FOREIGN KEY ([StockTicketId]) REFERENCES [wms].[StockTicket] ([Id])
);

