CREATE TABLE [wms].[WarehouseLocation] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF__WarehouseLoc__Id__6BCEF5F8] DEFAULT (newsequentialid()) NOT NULL,
    [WarehouseId] UNIQUEIDENTIFIER   NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [Store]       NVARCHAR (150)     NOT NULL,
    [BinNumber]   NVARCHAR (50)      NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF__Warehouse__Creat__6CC31A31] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_WarehouseLocation] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WarehouseLocation_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_WarehouseLocation_WarehouseId]
    ON [wms].[WarehouseLocation]([WarehouseId] ASC);

