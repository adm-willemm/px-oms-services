CREATE TABLE [dbo].[TbldberrorLog] (
    [DbErrorId]       INT           IDENTITY (1, 1) NOT FOR REPLICATION NOT NULL,
    [DbErrorNumber]   INT           NOT NULL,
    [DbErrorMsg]      VARCHAR (MAX) NULL,
    [DbErrorDate]     DATETIME      NOT NULL,
    [DbErrorLocation] VARCHAR (100) NULL
);

