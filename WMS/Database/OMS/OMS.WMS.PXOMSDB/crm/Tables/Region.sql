CREATE TABLE [crm].[Region] (
    [Id]                  UNIQUEIDENTIFIER   CONSTRAINT [DF_Region_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CountryId]           INT                NOT NULL,
    [Code]                NVARCHAR (20)      NOT NULL,
    [Description]         NVARCHAR (100)     NOT NULL,
    [ProvinceId]          INT                NULL,
    [SubDistrict]         NVARCHAR (100)     NULL,
    [MagisterialDistrict] NVARCHAR (100)     NULL,
    [PostalCode]          NVARCHAR (10)      NULL,
    [mig_mag_district_id] INT                NULL,
    [mig_district_id]     INT                NULL,
    [SortId]              INT                NOT NULL,
    [IsDeleted]           BIT                NOT NULL,
    [IsActive]            BIT                NOT NULL,
    [Created]             DATETIMEOFFSET (7) CONSTRAINT [DF__Region__Created__2C1E8537] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           UNIQUEIDENTIFIER   NOT NULL,
    [Modified]            DATETIMEOFFSET (7) NULL,
    [ModifiedBy]          UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Region_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Region_Country] FOREIGN KEY ([CountryId]) REFERENCES [crm].[Country] ([Id]),
    CONSTRAINT [FK_Region_Province] FOREIGN KEY ([ProvinceId]) REFERENCES [crm].[Province] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Region_CountryId]
    ON [crm].[Region]([CountryId] ASC);

