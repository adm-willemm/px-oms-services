CREATE TABLE [wms].[CourierDriver] (
    [CourierId]   UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseId] UNIQUEIDENTIFIER   NOT NULL,
    [PersonId]    UNIQUEIDENTIFIER   NOT NULL,
    [IdCardScan]  NVARCHAR (250)     CONSTRAINT [DF__CourierDr__IdCar__30E33A54] DEFAULT ('') NOT NULL,
    [CellNumber]  NVARCHAR (50)      NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF__CourierDr__Creat__32CB82C6] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CourierDriver] PRIMARY KEY CLUSTERED ([CourierId] ASC, [PersonId] ASC, [WarehouseId] ASC),
    CONSTRAINT [FK_CourierDriver_Company] FOREIGN KEY ([CourierId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_CourierDriver_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK_CourierDriver_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_CourierDriver_CourierId]
    ON [wms].[CourierDriver]([CourierId] ASC);

