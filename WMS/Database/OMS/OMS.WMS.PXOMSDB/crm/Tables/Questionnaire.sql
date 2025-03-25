CREATE TABLE [crm].[Questionnaire] (
    [Id]            UNIQUEIDENTIFIER   CONSTRAINT [DF__Questionnair__Id__542C7691] DEFAULT (newsequentialid()) NOT NULL,
    [JobCardTypeId] INT                NOT NULL,
    [Description]   NVARCHAR (150)     NOT NULL,
    [IsDeleted]     BIT                NOT NULL,
    [IsActive]      BIT                NOT NULL,
    [Created]       DATETIMEOFFSET (7) CONSTRAINT [DF__Questionn__Creat__55209ACA] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Questionnaire] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Questionnaire_JobCardType] FOREIGN KEY ([JobCardTypeId]) REFERENCES [crm].[JobCardType] ([Id])
);

