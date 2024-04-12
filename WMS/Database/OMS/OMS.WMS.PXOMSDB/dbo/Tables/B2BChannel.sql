CREATE TABLE [dbo].[B2BChannel] (
    [Id]          INT              IDENTITY (1, 1) NOT NULL,
    [Code]        NVARCHAR (10)    NOT NULL,
    [Description] NVARCHAR (150)   NULL,
    [IsActive]    BIT              NOT NULL,
    [IsDeleted]   BIT              NOT NULL,
    [Created]     DATETIME         NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER NOT NULL,
    [Modified]    DATETIME         NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_B2BChannel] PRIMARY KEY CLUSTERED ([Id] ASC)
);

