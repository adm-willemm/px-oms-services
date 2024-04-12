CREATE TABLE [wrkflw].[Workflow] (
    [Id]             UNIQUEIDENTIFIER   CONSTRAINT [DF__Workflow__Id__7093AB15] DEFAULT (newsequentialid()) NOT NULL,
    [WorkflowTypeId] INT                NOT NULL,
    [IsDeleted]      BIT                NOT NULL,
    [IsActive]       BIT                NOT NULL,
    [Created]        DATETIMEOFFSET (7) CONSTRAINT [DF__Workflow__Create__7187CF4E] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      UNIQUEIDENTIFIER   NOT NULL,
    [Modified]       DATETIMEOFFSET (7) NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Workflow] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Workflow_WorkflowType] FOREIGN KEY ([WorkflowTypeId]) REFERENCES [wrkflw].[WorkflowType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Workflow_WorkflowTypeId]
    ON [wrkflw].[Workflow]([WorkflowTypeId] ASC);

