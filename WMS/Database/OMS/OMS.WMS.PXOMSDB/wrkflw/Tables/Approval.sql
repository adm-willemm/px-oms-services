CREATE TABLE [wrkflw].[Approval] (
    [Id]             UNIQUEIDENTIFIER   CONSTRAINT [DF_Approval_Id] DEFAULT (newsequentialid()) NOT NULL,
    [WorkflowTypeId] INT                NOT NULL,
    [ApprovalTypeId] INT                NOT NULL,
    [Description]    NVARCHAR (100)     NOT NULL,
    [IsDeleted]      BIT                NOT NULL,
    [IsActive]       BIT                NOT NULL,
    [Created]        DATETIMEOFFSET (7) CONSTRAINT [DF_Approval_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      UNIQUEIDENTIFIER   NOT NULL,
    [Modified]       DATETIMEOFFSET (7) NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Approval] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Approval_ApprovalType] FOREIGN KEY ([ApprovalTypeId]) REFERENCES [wrkflw].[ApprovalType] ([Id]),
    CONSTRAINT [FK_Approval_WorkflowType] FOREIGN KEY ([WorkflowTypeId]) REFERENCES [wrkflw].[WorkflowType] ([Id])
);

