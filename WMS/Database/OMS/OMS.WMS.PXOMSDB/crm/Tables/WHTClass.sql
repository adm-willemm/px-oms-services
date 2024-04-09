CREATE TABLE [crm].[WHTClass] (
    [Id]             INT                IDENTITY (1, 1) NOT NULL,
    [WHTTypeId]      INT                NOT NULL,
    [Code]           NVARCHAR (20)      NOT NULL,
    [Description]    NVARCHAR (100)     NOT NULL,
    [WHTWagerAmount] FLOAT (53)         CONSTRAINT [DF_WHTClass_WHTWagerAmount] DEFAULT ((0.00)) NOT NULL,
    [WHTValAmount]   FLOAT (53)         CONSTRAINT [DF_WHTClass_WHTValAmount] DEFAULT ((0.00)) NOT NULL,
    [SortId]         INT                NOT NULL,
    [IsActive]       BIT                NOT NULL,
    [Created]        DATETIMEOFFSET (7) CONSTRAINT [DF_WHTClass_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      UNIQUEIDENTIFIER   NOT NULL,
    [Modified]       DATETIMEOFFSET (7) NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_WHTClass] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WHTClass_WHTType] FOREIGN KEY ([WHTTypeId]) REFERENCES [crm].[WHTType] ([Id])
);

