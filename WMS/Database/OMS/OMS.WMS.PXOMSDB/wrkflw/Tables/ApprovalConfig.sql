CREATE TABLE [wrkflw].[ApprovalConfig] (
    [Id]         UNIQUEIDENTIFIER   CONSTRAINT [DF_ApprovalConfig_Id] DEFAULT (newsequentialid()) NOT NULL,
    [ApprovalId] UNIQUEIDENTIFIER   NOT NULL,
    [IsDeleted]  BIT                NOT NULL,
    [IsActive]   BIT                NOT NULL,
    [Created]    DATETIMEOFFSET (7) CONSTRAINT [DF_ApprovalConfig_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER   NOT NULL,
    [Modified]   DATETIMEOFFSET (7) NULL,
    [ModifiedBy] UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_ApprovalConfig] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ApprovalConfig_Approval] FOREIGN KEY ([ApprovalId]) REFERENCES [wrkflw].[Approval] ([Id])
);

