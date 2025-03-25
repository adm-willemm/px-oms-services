CREATE TABLE [crm].[CompanyApprovalEvidence] (
    [Id]                       UNIQUEIDENTIFIER   CONSTRAINT [DF_CompanyApprovalEvidence_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyApprovalHeaderId]  UNIQUEIDENTIFIER   NOT NULL,
    [ActionRequestUrl]         NVARCHAR (250)     NOT NULL,
    [PersonId]                 UNIQUEIDENTIFIER   NOT NULL,
    [Note]                     NVARCHAR (250)     NOT NULL,
    [ApprovalEvidenceStatusId] INT                NOT NULL,
    [IsDeleted]                BIT                NOT NULL,
    [IsActive]                 BIT                NOT NULL,
    [Created]                  DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyApprovalEvidence_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                 DATETIMEOFFSET (7) NULL,
    [ModifiedBy]               UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyApprovalEvidence] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CompanyApprovalEvidence_ApprovalEvidenceStatus1] FOREIGN KEY ([ApprovalEvidenceStatusId]) REFERENCES [wrkflw].[ApprovalEvidenceStatus] ([Id]),
    CONSTRAINT [FK_CompanyApprovalEvidence_CompanyApprovalHeader] FOREIGN KEY ([CompanyApprovalHeaderId]) REFERENCES [crm].[CompanyApprovalHeader] ([CompanyApprovalHeaderId]),
    CONSTRAINT [FK_CompanyApprovalEvidence_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id])
);

