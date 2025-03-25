CREATE TABLE [crm].[Province] (
    [Id]          INT                IDENTITY (1, 1) NOT NULL,
    [CountryId]   INT                NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [SortId]      INT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_Province_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Province] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Province_Country] FOREIGN KEY ([CountryId]) REFERENCES [crm].[Country] ([Id])
);

