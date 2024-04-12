CREATE TABLE [crm].[ContactDetail] (
    [Id]                  UNIQUEIDENTIFIER   CONSTRAINT [DF__ContactDetai__Id__1D66518C] DEFAULT (newsequentialid()) NOT NULL,
    [ContactDetailTypeId] INT                NOT NULL,
    [CompanyId]           UNIQUEIDENTIFIER   NULL,
    [PersonId]            UNIQUEIDENTIFIER   NULL,
    [ContactTypeId]       INT                NULL,
    [ContactValue]        NVARCHAR (150)     NOT NULL,
    [IsDeleted]           BIT                NOT NULL,
    [IsActive]            BIT                NOT NULL,
    [Created]             DATETIMEOFFSET (7) CONSTRAINT [DF__ContactDe__Creat__1E5A75C5] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           UNIQUEIDENTIFIER   NOT NULL,
    [Modified]            DATETIMEOFFSET (7) NULL,
    [ModifiedBy]          UNIQUEIDENTIFIER   NULL,
    [IsPrimary]           BIT                CONSTRAINT [DF_ContactDetail_IsPrimary] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_ContactDetail] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ContactDetail_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_ContactDetail_ContactDetailType] FOREIGN KEY ([ContactDetailTypeId]) REFERENCES [crm].[ContactDetailType] ([Id]),
    CONSTRAINT [FK_ContactDetail_ContactType] FOREIGN KEY ([ContactTypeId]) REFERENCES [crm].[ContactType] ([Id]),
    CONSTRAINT [FK_ContactDetail_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_ContactDetail_ContactDetailTypeId]
    ON [crm].[ContactDetail]([ContactDetailTypeId] ASC);

