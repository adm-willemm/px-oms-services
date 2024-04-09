CREATE TABLE [crm].[BankBranch] (
    [Id]          INT                IDENTITY (1, 1) NOT NULL,
    [BankId]      INT                NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [SortId]      INT                NOT NULL,
    [IsDefault]   BIT                CONSTRAINT [DF_BankBranch_IsDefault] DEFAULT ((0)) NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_BankBranch_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_BankBranch] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_BankBranch_Bank] FOREIGN KEY ([BankId]) REFERENCES [crm].[Bank] ([Id])
);

