CREATE TABLE [wms].[WarehouseNotification] (
    [Id]          UNIQUEIDENTIFIER   DEFAULT (newsequentialid()) NOT NULL,
    [EventTypeId] INT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_WarehouseNotification] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WarehouseNotification_EventType] FOREIGN KEY ([EventTypeId]) REFERENCES [wms].[EventType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_WarehouseNotification_EventTypeId]
    ON [wms].[WarehouseNotification]([EventTypeId] ASC);

