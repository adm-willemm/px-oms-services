CREATE TABLE [wms].[StockTake] (
    [Id]                 UNIQUEIDENTIFIER   DEFAULT (newsequentialid()) NOT NULL,
    [AccountingPeriodId] UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseId]        UNIQUEIDENTIFIER   NOT NULL,
    [StockTakeStatusId]  INT                NOT NULL,
    [Description]        NVARCHAR (100)     NOT NULL,
    [IsActive]           BIT                NOT NULL,
    [Created]            DATETIMEOFFSET (7) DEFAULT (getdate()) NOT NULL,
    [CreatedBy]          UNIQUEIDENTIFIER   NOT NULL,
    [Modified]           DATETIMEOFFSET (7) NULL,
    [ModifiedBy]         UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_StockTake] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StockTake_AccountingPeriod] FOREIGN KEY ([AccountingPeriodId]) REFERENCES [wms].[AccountingPeriod] ([Id]),
    CONSTRAINT [FK_StockTake_StockTakeStatus] FOREIGN KEY ([StockTakeStatusId]) REFERENCES [wms].[StockTakeStatus] ([Id]),
    CONSTRAINT [FK_StockTake_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_StockTake_AccountingPeriodId]
    ON [wms].[StockTake]([AccountingPeriodId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTake_StockTakeStatusId]
    ON [wms].[StockTake]([StockTakeStatusId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_StockTake_WarehouseId]
    ON [wms].[StockTake]([WarehouseId] ASC);

