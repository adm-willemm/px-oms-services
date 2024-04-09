CREATE TABLE [wms].[WarehouseType] (
    [Id]            INT                IDENTITY (1, 1) NOT NULL,
    [Code]          NVARCHAR (20)      NOT NULL,
    [Description]   NVARCHAR (100)     NOT NULL,
    [IsOperational] BIT                NOT NULL,
    [SortId]        INT                NOT NULL,
    [IsActive]      BIT                NOT NULL,
    [Created]       DATETIMEOFFSET (7) CONSTRAINT [DF__Warehouse__Creat__1CDC41A7] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_WarehouseType] PRIMARY KEY CLUSTERED ([Id] ASC)
);

