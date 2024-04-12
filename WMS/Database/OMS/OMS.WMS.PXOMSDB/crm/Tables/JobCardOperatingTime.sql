CREATE TABLE [crm].[JobCardOperatingTime] (
    [Id]              UNIQUEIDENTIFIER   CONSTRAINT [DF_JobCardOperatingTime_Id] DEFAULT (newsequentialid()) NOT NULL,
    [JobCardId]       UNIQUEIDENTIFIER   NOT NULL,
    [JobCardStatusId] INT                NOT NULL,
    [RecordedAt]      DATETIMEOFFSET (7) NOT NULL,
    [OdometerReading] NVARCHAR (50)      NOT NULL,
    [GPSCoOrdinates]  NVARCHAR (50)      NOT NULL,
    CONSTRAINT [PK_JobCardOperatingTime_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_JobCardOperatingTime_JobCard] FOREIGN KEY ([JobCardId]) REFERENCES [crm].[JobCard] ([Id]),
    CONSTRAINT [FK_JobCardOperatingTime_JobCardStatus] FOREIGN KEY ([JobCardStatusId]) REFERENCES [crm].[JobCardStatus] ([Id])
);

