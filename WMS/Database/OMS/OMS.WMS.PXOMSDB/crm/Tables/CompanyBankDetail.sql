CREATE TABLE [crm].[CompanyBankDetail] (
    [Id]                UNIQUEIDENTIFIER   CONSTRAINT [DF_CompanyBankDetail_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]         UNIQUEIDENTIFIER   NOT NULL,
    [BankId]            INT                NOT NULL,
    [BankBranchId]      INT                NOT NULL,
    [BankAccountTypeId] INT                NOT NULL,
    [AccountNo]         NVARCHAR (100)     NOT NULL,
    [IsVerified]        BIT                CONSTRAINT [DF_CompanyBankDetail_IsVerified] DEFAULT ((0)) NOT NULL,
    [IsDeleted]         BIT                NOT NULL,
    [IsActive]          BIT                NOT NULL,
    [Created]           DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyBankDetail_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]         UNIQUEIDENTIFIER   NOT NULL,
    [Modified]          DATETIMEOFFSET (7) NULL,
    [ModifiedBy]        UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyBankDetail] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CompanyBankDetail_Bank] FOREIGN KEY ([BankId]) REFERENCES [crm].[Bank] ([Id]),
    CONSTRAINT [FK_CompanyBankDetail_BankAccountType] FOREIGN KEY ([BankAccountTypeId]) REFERENCES [crm].[BankAccountType] ([Id]),
    CONSTRAINT [FK_CompanyBankDetail_BankBranch] FOREIGN KEY ([BankBranchId]) REFERENCES [crm].[BankBranch] ([Id]),
    CONSTRAINT [FK_CompanyBankDetail_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id])
);

