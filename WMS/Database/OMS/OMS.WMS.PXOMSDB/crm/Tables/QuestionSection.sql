CREATE TABLE [crm].[QuestionSection] (
    [Id]              INT                IDENTITY (1, 1) NOT NULL,
    [QuestionnaireId] UNIQUEIDENTIFIER   NOT NULL,
    [Code]            NVARCHAR (20)      NOT NULL,
    [Description]     NVARCHAR (100)     NOT NULL,
    [SortId]          INT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF_QuestionSection_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_QuestionSection] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_QuestionSection_Questionnaire] FOREIGN KEY ([QuestionnaireId]) REFERENCES [crm].[Questionnaire] ([Id])
);

