CREATE TABLE [crm].[CompanyApprovalEvidenceStatusChange] (
    [Id]                        INT                IDENTITY (1, 1) NOT NULL,
    [CompanyApprovalEvidenceId] UNIQUEIDENTIFIER   NOT NULL,
    [ApprovalEvidenceStatusId]  INT                NOT NULL,
    [Note]                      NVARCHAR (250)     NOT NULL,
    [SortId]                    INT                NOT NULL,
    [IsDeleted]                 BIT                NOT NULL,
    [IsActive]                  BIT                NOT NULL,
    [Created]                   DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyApprovalEvidenceStatusChange_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                 UNIQUEIDENTIFIER   NOT NULL,
    [Modified]                  DATETIMEOFFSET (7) NULL,
    [ModifiedBy]                UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyApprovalEvidenceStatusChange] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CompanyApprovalEvidenceStatusChange_ApprovalEvidenceStatus] FOREIGN KEY ([ApprovalEvidenceStatusId]) REFERENCES [wrkflw].[ApprovalEvidenceStatus] ([Id]),
    CONSTRAINT [FK_CompanyApprovalEvidenceStatusChange_CompanyApprovalEvidence] FOREIGN KEY ([CompanyApprovalEvidenceId]) REFERENCES [crm].[CompanyApprovalEvidence] ([Id])
);

