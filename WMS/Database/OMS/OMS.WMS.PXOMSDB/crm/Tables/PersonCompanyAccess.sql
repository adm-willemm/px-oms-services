CREATE TABLE [crm].[PersonCompanyAccess] (
    [PersonId]  UNIQUEIDENTIFIER NOT NULL,
    [CompanyId] UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY CLUSTERED ([PersonId] ASC, [CompanyId] ASC),
    FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK__PersonCom__Compa__4D76EE0F] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id])
);

