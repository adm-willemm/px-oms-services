CREATE TABLE [wms].[Warehouse] (
    [Id]                 UNIQUEIDENTIFIER   CONSTRAINT [DF__Warehouse__Id__7C3A67EB] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]          UNIQUEIDENTIFIER   NULL,
    [PersonId]           UNIQUEIDENTIFIER   NULL,
    [RegionId]           UNIQUEIDENTIFIER   NULL,
    [ManagerId]          UNIQUEIDENTIFIER   NULL,
    [WarehouseTypeId]    INT                NOT NULL,
    [ParentWarehouseId]  UNIQUEIDENTIFIER   NULL,
    [Code]               NVARCHAR (40)      NOT NULL,
    [Description]        NVARCHAR (200)     NOT NULL,
    [GPSLocation]        NVARCHAR (200)     CONSTRAINT [DF_Warehouse_GPSLocation] DEFAULT ('') NOT NULL,
    [Notes]              NVARCHAR (200)     NULL,
    [SageEvoTypeId]      INT                CONSTRAINT [DF_Warehouse_SageEvoTypeId] DEFAULT ((0)) NOT NULL,
    [CanReceivePR]       BIT                CONSTRAINT [DF_Warehouse_CanReceivePR] DEFAULT ((0)) NOT NULL,
    [CanReceive]         BIT                CONSTRAINT [DF_Warehouse_CanReceive] DEFAULT ((1)) NOT NULL,
    [CanDispatch]        BIT                CONSTRAINT [DF_Warehouse_CanDispatch] DEFAULT ((1)) NOT NULL,
    [AllowBuyInto]       BIT                CONSTRAINT [DF_Warehouse_AllowBuyInto] DEFAULT ((0)) NOT NULL,
    [AllowSellFrom]      BIT                CONSTRAINT [DF_Warehouse_AllowSellFrom] DEFAULT ((0)) NOT NULL,
    [AllowNegativeStock] BIT                CONSTRAINT [DF_Warehouse_AllowNegativeStock] DEFAULT ((0)) NOT NULL,
    [AllowBinLocations]  BIT                CONSTRAINT [DF_Warehouse_AllowBinLocations] DEFAULT ((0)) NOT NULL,
    [mig_wh_id]          INT                NULL,
    [mig_typ_id]         INT                NULL,
    [IsDeleted]          BIT                CONSTRAINT [DF_Warehouse_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]           BIT                NOT NULL,
    [Created]            DATETIMEOFFSET (7) CONSTRAINT [DF__Warehouse__Creat__7D2E8C24] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]          UNIQUEIDENTIFIER   NOT NULL,
    [Modified]           DATETIMEOFFSET (7) NULL,
    [ModifiedBy]         UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Warehouse] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Warehouse_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_Warehouse_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK_Warehouse_Region] FOREIGN KEY ([RegionId]) REFERENCES [crm].[Region] ([Id]),
    CONSTRAINT [FK_Warehouse_Warehouse] FOREIGN KEY ([ParentWarehouseId]) REFERENCES [wms].[Warehouse] ([Id]),
    CONSTRAINT [FK_Warehouse_WarehouseType] FOREIGN KEY ([WarehouseTypeId]) REFERENCES [wms].[WarehouseType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Warehouse_WarehouseTypeId]
    ON [wms].[Warehouse]([WarehouseTypeId] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_WH_PersonId]
    ON [wms].[Warehouse]([PersonId] ASC) WHERE ([PersonId] IS NOT NULL);

