CREATE TABLE [crm].[CRMTeam] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF_CRMTeam_Id] DEFAULT (newsequentialid()) NOT NULL,
    [Description] NVARCHAR (50)      NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_CRMTeam_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CRMTeam] PRIMARY KEY CLUSTERED ([Id] ASC)
);

