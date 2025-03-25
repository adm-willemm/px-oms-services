CREATE TABLE [crm].[Supplier] (
    [CompanyId]   UNIQUEIDENTIFIER NOT NULL,
    [Code]        NVARCHAR (50)    NOT NULL,
    [Description] NVARCHAR (100)   NOT NULL,
    CONSTRAINT [PK_Supplier] PRIMARY KEY CLUSTERED ([CompanyId] ASC),
    CONSTRAINT [FK_Supplier_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id])
);

