CREATE TABLE [crm].[PublicHoliday] (
    [Id]          INT                IDENTITY (1, 1) NOT NULL,
    [Code]        NVARCHAR (20)      NOT NULL,
    [Description] NVARCHAR (100)     NOT NULL,
    [HolidayDate] DATE               NOT NULL,
    [SortId]      INT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_PublicHoliday_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_PublicHoliday] PRIMARY KEY CLUSTERED ([Id] ASC)
);

