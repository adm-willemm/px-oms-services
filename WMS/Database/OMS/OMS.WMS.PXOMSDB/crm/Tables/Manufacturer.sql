CREATE TABLE [crm].[Manufacturer] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF_Manufacturer_Id] DEFAULT (newsequentialid()) NOT NULL,
    [Code]        NVARCHAR (50)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_Manufacturer_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Manufacturer] PRIMARY KEY CLUSTERED ([Id] ASC)
);

