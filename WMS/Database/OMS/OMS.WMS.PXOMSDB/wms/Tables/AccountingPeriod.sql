CREATE TABLE [wms].[AccountingPeriod] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF__AccountingPe__Id__2D47B39A] DEFAULT (newsequentialid()) NOT NULL,
    [Year]        INT                NOT NULL,
    [PeriodNo]    NCHAR (10)         NOT NULL,
    [ClosingDate] DATETIMEOFFSET (7) NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsClosed]    BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF__Accountin__Creat__2E3BD7D3] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_AccountingPeriod] PRIMARY KEY CLUSTERED ([Id] ASC)
);

