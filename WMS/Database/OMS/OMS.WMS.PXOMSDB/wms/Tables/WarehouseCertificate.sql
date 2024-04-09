CREATE TABLE [wms].[WarehouseCertificate] (
    [Id]           UNIQUEIDENTIFIER   CONSTRAINT [DF__WarehouseCer__Id__670A40DB] DEFAULT (newsequentialid()) NOT NULL,
    [WarehouseId]  UNIQUEIDENTIFIER   NOT NULL,
    [CertContent]  VARBINARY (250)    NOT NULL,
    [FriendlyName] NVARCHAR (200)     NOT NULL,
    [Thumbprint]   NVARCHAR (250)     NOT NULL,
    [ValidFrom]    DATETIME           NOT NULL,
    [ValidTo]      DATETIME           NOT NULL,
    [IsDeleted]    BIT                NOT NULL,
    [IsActive]     BIT                NOT NULL,
    [Created]      DATETIMEOFFSET (7) CONSTRAINT [DF__Warehouse__Creat__67FE6514] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]    UNIQUEIDENTIFIER   NOT NULL,
    [Modified]     DATETIMEOFFSET (7) NULL,
    [ModifiedBy]   UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_WarehouseCertificate] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WarehouseCertificate_Warehouse] FOREIGN KEY ([WarehouseId]) REFERENCES [wms].[Warehouse] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_WarehouseCertificate_WarehouseId]
    ON [wms].[WarehouseCertificate]([WarehouseId] ASC);

