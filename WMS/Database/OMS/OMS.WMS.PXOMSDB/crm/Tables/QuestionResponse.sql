CREATE TABLE [crm].[QuestionResponse] (
    [Id]              UNIQUEIDENTIFIER   CONSTRAINT [DF__QuestionResp__Id__7834CCDD] DEFAULT (newsequentialid()) NOT NULL,
    [QuestionnaireId] UNIQUEIDENTIFIER   NOT NULL,
    [QuestionId]      UNIQUEIDENTIFIER   NOT NULL,
    [JobCardId]       UNIQUEIDENTIFIER   NOT NULL,
    [Description]     NVARCHAR (150)     NOT NULL,
    [IsDeleted]       BIT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF__QuestionR__Creat__7928F116] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_QuestionResponse] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_QuestionResponse_Question] FOREIGN KEY ([QuestionId]) REFERENCES [crm].[Question] ([Id]),
    CONSTRAINT [FK_QuestionResponse_QuestionnaireResponse] FOREIGN KEY ([QuestionnaireId], [JobCardId]) REFERENCES [crm].[QuestionnaireResponse] ([QuestionnaireId], [JobCardId])
);


GO
CREATE NONCLUSTERED INDEX [IX_QuestionResponse_QuestionId]
    ON [crm].[QuestionResponse]([QuestionId] ASC);

