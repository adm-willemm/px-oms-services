CREATE TABLE [crm].[CompanyApprovalHeader] (
    [CompanyApprovalHeaderId] UNIQUEIDENTIFIER   CONSTRAINT [DF_CompanyApprovalHeader_CompanyApprovalHeaderId] DEFAULT (newsequentialid()) NOT NULL,
    [ApprovalId]              UNIQUEIDENTIFIER   NOT NULL,
    [CompanyId]               UNIQUEIDENTIFIER   NOT NULL,
    [IsDeleted]               BIT                NOT NULL,
    [IsActive]                BIT                NOT NULL,
    [Created]                 DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyApprovalHeader_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]               UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                DATETIMEOFFSET (7) NULL,
    [ModifiedBy]              UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyApprovalHeader_1] PRIMARY KEY CLUSTERED ([CompanyApprovalHeaderId] ASC),
    CONSTRAINT [FK_CompanyApprovalHeader_Approval] FOREIGN KEY ([ApprovalId]) REFERENCES [wrkflw].[Approval] ([Id]),
    CONSTRAINT [FK_CompanyApprovalHeader_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id])
);

