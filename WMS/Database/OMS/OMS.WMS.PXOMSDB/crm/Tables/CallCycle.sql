CREATE TABLE [crm].[CallCycle] (
    [Id]             UNIQUEIDENTIFIER   CONSTRAINT [DF_CallCycle_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CycleNo]        INT                NOT NULL,
    [Description]    NVARCHAR (100)     NOT NULL,
    [FromDate]       DATE               NOT NULL,
    [ToDate]         DATE               NOT NULL,
    [IsComplete]     BIT                CONSTRAINT [DF_CallCycle_IsComplete] DEFAULT ((0)) NOT NULL,
    [IncludeWeekend] BIT                CONSTRAINT [DF_CallCycle_IncludeWeekend] DEFAULT ((0)) NOT NULL,
    [IsActive]       BIT                NOT NULL,
    [Created]        DATETIMEOFFSET (7) CONSTRAINT [DF_CallCycle_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      UNIQUEIDENTIFIER   NOT NULL,
    [Modified]       DATETIMEOFFSET (7) NULL,
    [ModifiedBy]     UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CallCycle_1] PRIMARY KEY CLUSTERED ([Id] ASC)
);

