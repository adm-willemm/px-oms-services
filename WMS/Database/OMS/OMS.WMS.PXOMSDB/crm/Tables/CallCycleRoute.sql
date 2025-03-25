CREATE TABLE [crm].[CallCycleRoute] (
    [Id]          UNIQUEIDENTIFIER CONSTRAINT [DF_CallCycleRoute_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CallCycleId] UNIQUEIDENTIFIER NOT NULL,
    [RouteDate]   DATE             NOT NULL,
    [RouteNo]     INT              NOT NULL,
    CONSTRAINT [PK_CallCycleRoute] PRIMARY KEY CLUSTERED ([Id] ASC)
);

