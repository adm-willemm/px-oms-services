CREATE TABLE [media].[JobCardPhoto] (
    [JobCardId] UNIQUEIDENTIFIER NOT NULL,
    [PhotoId]   UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_JobCardPhoto] PRIMARY KEY CLUSTERED ([JobCardId] ASC, [PhotoId] ASC),
    CONSTRAINT [FK_JobCardPhoto_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_JobCardPhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id])
);

