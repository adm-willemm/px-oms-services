CREATE TABLE [crm].[BusinessDay] (
    [Id]         INT              IDENTITY (1, 1) NOT NULL,
    [Day]        NVARCHAR (100)   CONSTRAINT [DF_BusinessDay_Description] DEFAULT ('') NOT NULL,
    [IsActive]   BIT              NULL,
    [IsDeleted]  BIT              NULL,
    [Created]    DATETIME         CONSTRAINT [DF_BusinessDay_Created] DEFAULT (getdate()) NULL,
    [CreatedBy]  UNIQUEIDENTIFIER CONSTRAINT [DF_BusinessDay_CreatedBy] DEFAULT ('00000000-0000-0000-0000-000000000000') NULL,
    [Modified]   DATETIME         NULL,
    [ModifiedBy] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_Days] PRIMARY KEY CLUSTERED ([Id] ASC)
);



