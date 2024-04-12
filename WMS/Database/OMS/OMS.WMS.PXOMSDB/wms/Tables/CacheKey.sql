CREATE TABLE [wms].[CacheKey] (
    [Id]         UNIQUEIDENTIFIER   DEFAULT (newsequentialid()) NOT NULL,
    [IsActive]   BIT                NOT NULL,
    [KeyName]    NVARCHAR (50)      NOT NULL,
    [KeyValue]   NVARCHAR (100)     NOT NULL,
    [Created]    DATETIMEOFFSET (7) DEFAULT (getdate()) NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER   NOT NULL,
    [Modified]   DATETIMEOFFSET (7) NULL,
    [ModifiedBy] UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CacheKey] PRIMARY KEY CLUSTERED ([Id] ASC)
);

