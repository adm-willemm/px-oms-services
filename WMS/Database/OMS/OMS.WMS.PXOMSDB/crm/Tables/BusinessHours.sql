CREATE TABLE [crm].[BusinessHours] (
    [Id]         INT              IDENTITY (1, 1) NOT NULL,
    [OpenTime]   TIME (7)         NOT NULL,
    [CloseTime]  TIME (7)         NOT NULL,
    [Created]    DATETIME         NULL,
    [CreatedBy]  UNIQUEIDENTIFIER NULL,
    [Modified]   DATETIME         NULL,
    [ModifiedBy] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_Times] PRIMARY KEY CLUSTERED ([Id] ASC)
);

