CREATE TABLE [dbo].[VATType] (
    [Id]          INT              IDENTITY (1, 1) NOT NULL,
    [Name]        NVARCHAR (30)    NOT NULL,
    [Description] NVARCHAR (150)   NULL,
    [SortId]      INT              NOT NULL,
    [IsActive]    BIT              NOT NULL,
    [IsDeleted]   BIT              NOT NULL,
    [Created]     DATETIME         NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER NOT NULL,
    [Modified]    DATETIME         NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_VATType] PRIMARY KEY CLUSTERED ([Id] ASC)
);

