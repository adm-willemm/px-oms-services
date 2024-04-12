CREATE TABLE [crm].[Address] (
    [Id]             UNIQUEIDENTIFIER   CONSTRAINT [DF__Address__Id__375B2DB9] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]      UNIQUEIDENTIFIER   NULL,
    [PersonId]       UNIQUEIDENTIFIER   NULL,
    [AddressTypeId]  INT                NULL,
    [IsPrimary]      BIT                CONSTRAINT [DF_Address_IsPrimary] DEFAULT ((0)) NULL,
    [RegionId]       UNIQUEIDENTIFIER   NOT NULL,
    [Line1]          NVARCHAR (200)     NOT NULL,
    [Line2]          NVARCHAR (100)     NULL,
    [Line3]          NVARCHAR (100)     NULL,
    [Line4]          NVARCHAR (100)     CONSTRAINT [DF__Address__Line4__384F51F2] DEFAULT ('') NULL,
    [PostalCode]     NVARCHAR (20)      CONSTRAINT [DF__Address__PostalC__3943762B] DEFAULT ('') NULL,
    [City]           NVARCHAR (100)     NULL,
    [ProvinceId]     INT                NULL,
    [GPSCoOrdinates] NVARCHAR (100)     CONSTRAINT [DF__Address__GPSCoOr__3A379A64] DEFAULT ('') NULL,
    [mig_addr_id]    INT                NULL,
    [IsDeleted]      BIT                CONSTRAINT [DF_Address_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]       BIT                CONSTRAINT [DF_Address_IsActive] DEFAULT ((1)) NOT NULL,
    [Created]        DATETIMEOFFSET (7) CONSTRAINT [DF__Address__Created__3B2BBE9D] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      UNIQUEIDENTIFIER   NOT NULL,
    [Modified]       DATETIMEOFFSET (7) NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER   NULL,
    [SalesAreaId]    INT                NULL,
    CONSTRAINT [PK_Address] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Address_AddressType] FOREIGN KEY ([AddressTypeId]) REFERENCES [crm].[AddressType] ([Id]),
    CONSTRAINT [FK_Address_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_Address_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK_Address_Province] FOREIGN KEY ([ProvinceId]) REFERENCES [crm].[Province] ([Id]),
    CONSTRAINT [FK_Address_SalesArea] FOREIGN KEY ([SalesAreaId]) REFERENCES [dbo].[SalesArea] ([Id])
);



