CREATE TABLE [wms].[Courier] (
    [CompanyId] UNIQUEIDENTIFIER NOT NULL,
    [HasSLA]    BIT              NOT NULL,
    CONSTRAINT [PK_Courier_1] PRIMARY KEY CLUSTERED ([CompanyId] ASC),
    CONSTRAINT [FK_Courier_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id])
);

