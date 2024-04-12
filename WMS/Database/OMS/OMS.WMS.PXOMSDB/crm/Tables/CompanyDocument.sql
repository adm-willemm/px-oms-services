CREATE TABLE [crm].[CompanyDocument] (
    [CompanyId]   UNIQUEIDENTIFIER NOT NULL,
    [DocumentId]  UNIQUEIDENTIFIER NOT NULL,
    [ReferenceNo] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_CompanyDocument] PRIMARY KEY CLUSTERED ([CompanyId] ASC, [DocumentId] ASC),
    CONSTRAINT [FK_CompanyDocument_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_CompanyDocument_Document] FOREIGN KEY ([DocumentId]) REFERENCES [doc].[Document] ([Id])
);

