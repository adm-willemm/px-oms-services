CREATE TABLE [crm].[Suburb] (
    [Id]          INT                IDENTITY (1, 1) NOT NULL,
    [ProvinceId]  INT                NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [CultureInfo] NVARCHAR (20)      NOT NULL,
    [SortId]      INT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_Suburb_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Suburb] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Suburb_Province] FOREIGN KEY ([ProvinceId]) REFERENCES [crm].[Province] ([Id])
);

