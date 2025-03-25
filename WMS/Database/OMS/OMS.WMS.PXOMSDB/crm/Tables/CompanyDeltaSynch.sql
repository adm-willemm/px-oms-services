CREATE TABLE [crm].[CompanyDeltaSynch] (
    [Id]         UNIQUEIDENTIFIER   CONSTRAINT [DF_CompanyDeltaSynch_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]  UNIQUEIDENTIFIER   NOT NULL,
    [SynchDate]  DATETIME           NOT NULL,
    [IsComplete] BIT                CONSTRAINT [DF_CompanyDeltaSynch_IsComplete] DEFAULT ((0)) NOT NULL,
    [IsActive]   BIT                NOT NULL,
    [Created]    DATETIMEOFFSET (7) CONSTRAINT [DF_CompanyDeltaSynch_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER   NOT NULL,
    [Modified]   DATETIMEOFFSET (7) NULL,
    [ModifiedBy] UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CompanyDeltaSynch] PRIMARY KEY CLUSTERED ([Id] ASC)
);

