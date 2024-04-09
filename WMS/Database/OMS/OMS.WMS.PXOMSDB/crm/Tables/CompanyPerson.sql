CREATE TABLE [crm].[CompanyPerson] (
    [CompanyId] UNIQUEIDENTIFIER NOT NULL,
    [PersonId]  UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_CompanyPerson_1] PRIMARY KEY CLUSTERED ([CompanyId] ASC, [PersonId] ASC),
    CONSTRAINT [FK_CompanyPerson_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_CompanyPerson_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id])
);

