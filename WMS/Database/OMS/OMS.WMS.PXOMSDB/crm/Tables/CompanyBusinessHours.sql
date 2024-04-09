CREATE TABLE [crm].[CompanyBusinessHours] (
    [Id]             INT              IDENTITY (1, 1) NOT NULL,
    [BusinessHourId] INT              NOT NULL,
    [BusinessDayId]  INT              NOT NULL,
    [CompanyId]      UNIQUEIDENTIFIER NOT NULL,
    [Created]        DATETIME         NULL,
    [CreatedBy]      UNIQUEIDENTIFIER NULL,
    [Modified]       DATETIME         NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_BusinessHours] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_BusinessHours_Company] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[Company] ([Id]),
    CONSTRAINT [FK_CompanyBusinessHours_BusinessDay] FOREIGN KEY ([BusinessDayId]) REFERENCES [crm].[BusinessDay] ([Id]),
    CONSTRAINT [FK_CompanyBusinessHours_BusinessHours] FOREIGN KEY ([BusinessHourId]) REFERENCES [crm].[BusinessHours] ([Id])
);

