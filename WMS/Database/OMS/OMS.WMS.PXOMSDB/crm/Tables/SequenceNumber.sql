CREATE TABLE [crm].[SequenceNumber] (
    [Id]          INT                NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_SequenceNumber] PRIMARY KEY CLUSTERED ([Id] ASC)
);

