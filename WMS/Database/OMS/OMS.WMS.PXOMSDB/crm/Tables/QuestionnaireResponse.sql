CREATE TABLE [crm].[QuestionnaireResponse] (
    [QuestionnaireId] UNIQUEIDENTIFIER NOT NULL,
    [JobCardId]       UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_QuestionnaireResponse_1] PRIMARY KEY CLUSTERED ([QuestionnaireId] ASC, [JobCardId] ASC),
    CONSTRAINT [FK_QuestionnaireResponse_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_QuestionnaireResponse_Questionnaire] FOREIGN KEY ([QuestionnaireId]) REFERENCES [crm].[Questionnaire] ([Id])
);

