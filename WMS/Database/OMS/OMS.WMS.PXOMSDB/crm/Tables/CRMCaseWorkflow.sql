CREATE TABLE [crm].[CRMCaseWorkflow] (
    [Id]               UNIQUEIDENTIFIER   CONSTRAINT [DF_CRMCaseWorkflow_Id] DEFAULT (newsequentialid()) NOT NULL,
    [WorkflowId]       UNIQUEIDENTIFIER   NOT NULL,
    [CRMRequestTypeId] INT                NOT NULL,
    [CompanyId]        UNIQUEIDENTIFIER   NULL,
    [StepName]         NVARCHAR (50)      NOT NULL,
    [FromStatusId]     INT                NOT NULL,
    [Action]           NVARCHAR (50)      NOT NULL,
    [ToStatusId]       INT                NOT NULL,
    [RequireApproval]  BIT                NOT NULL,
    [IsDeleted]        BIT                NOT NULL,
    [IsActive]         BIT                NOT NULL,
    [Created]          DATETIMEOFFSET (7) CONSTRAINT [DF_CRMCaseWorkflow_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        UNIQUEIDENTIFIER   NOT NULL,
    [Modified]         DATETIMEOFFSET (7) NULL,
    [ModifiedBy]       UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CRMCaseWorkflow] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CRMCaseWorkflow_Workflow] FOREIGN KEY ([WorkflowId]) REFERENCES [wrkflw].[Workflow] ([Id])
);

