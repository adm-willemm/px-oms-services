CREATE TABLE [wms].[Product] (
    [Id]                UNIQUEIDENTIFIER   CONSTRAINT [DF__Product__Id__49AEE81E] DEFAULT (newsequentialid()) NOT NULL,
    [ParentProductId]   UNIQUEIDENTIFIER   NULL,
    [SupplierId]        UNIQUEIDENTIFIER   NOT NULL,
    [ProductClassId]    INT                NOT NULL,
    [ProductStatusId]   INT                NOT NULL,
    [ProductTypeId]     INT                NOT NULL,
    [ProductCategoryId] INT                NOT NULL,
    [ManufacturerId]    UNIQUEIDENTIFIER   NULL,
    [IsComposite]       BIT                CONSTRAINT [DF_Product_IsComposite] DEFAULT ((0)) NOT NULL,
    [Code]              NVARCHAR (20)      NOT NULL,
    [Description]       NVARCHAR (200)     NOT NULL,
    [UnitPrice]         FLOAT (53)         CONSTRAINT [DF__Product__UnitPri__4AA30C57] DEFAULT ((0.00)) NOT NULL,
    [CurrencyId]        INT                NOT NULL,
    [EnforceUniqueness] BIT                NOT NULL,
    [IsDiscontinued]    BIT                NOT NULL,
    [mig_prod_id]       INT                NULL,
    [IsDeleted]         BIT                NOT NULL,
    [IsActive]          BIT                NOT NULL,
    [Created]           DATETIMEOFFSET (7) CONSTRAINT [DF__Product__Created__4B973090] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]         UNIQUEIDENTIFIER   NOT NULL,
    [Modified]          DATETIMEOFFSET (7) NULL,
    [ModifiedBy]        UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Product_Currency] FOREIGN KEY ([CurrencyId]) REFERENCES [crm].[Currency] ([Id]),
    CONSTRAINT [FK_Product_Manufacturer] FOREIGN KEY ([ManufacturerId]) REFERENCES [crm].[Manufacturer] ([Id]),
    CONSTRAINT [FK_Product_Product] FOREIGN KEY ([ParentProductId]) REFERENCES [wms].[Product] ([Id]),
    CONSTRAINT [FK_Product_ProductCategory] FOREIGN KEY ([ProductCategoryId]) REFERENCES [wms].[ProductCategory] ([Id]),
    CONSTRAINT [FK_Product_ProductClass] FOREIGN KEY ([ProductClassId]) REFERENCES [wms].[ProductClass] ([Id]),
    CONSTRAINT [FK_Product_ProductStatus] FOREIGN KEY ([ProductStatusId]) REFERENCES [wms].[ProductStatus] ([Id]),
    CONSTRAINT [FK_Product_ProductType] FOREIGN KEY ([ProductTypeId]) REFERENCES [wms].[ProductType] ([Id]),
    CONSTRAINT [FK_Product_Supplier] FOREIGN KEY ([SupplierId]) REFERENCES [crm].[Supplier] ([CompanyId])
);


GO
CREATE NONCLUSTERED INDEX [IX_Product_ProductStatusId]
    ON [wms].[Product]([ProductStatusId] ASC);

