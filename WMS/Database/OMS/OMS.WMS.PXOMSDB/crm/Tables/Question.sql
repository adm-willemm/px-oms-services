CREATE TABLE [crm].[Question] (
    [Id]                UNIQUEIDENTIFIER   CONSTRAINT [DF__Question__Id__0E591826] DEFAULT (newsequentialid()) NOT NULL,
    [QuestionnaireId]   UNIQUEIDENTIFIER   NOT NULL,
    [QuestionSectionId] INT                NOT NULL,
    [Description]       NVARCHAR (150)     NOT NULL,
    [SortId]            INT                NOT NULL,
    [IsDeleted]         BIT                NOT NULL,
    [IsActive]          BIT                NOT NULL,
    [Created]           DATETIMEOFFSET (7) CONSTRAINT [DF__Question__Create__0F4D3C5F] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]         UNIQUEIDENTIFIER   NOT NULL,
    [Modified]          DATETIMEOFFSET (7) NULL,
    [ModifiedBy]        UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Question] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Question_Questionnaire] FOREIGN KEY ([QuestionnaireId]) REFERENCES [crm].[Questionnaire] ([Id]),
    CONSTRAINT [FK_Question_QuestionSection] FOREIGN KEY ([QuestionSectionId]) REFERENCES [crm].[QuestionSection] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Question_QuestionnaireId]
    ON [crm].[Question]([QuestionnaireId] ASC);

