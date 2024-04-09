CREATE TABLE [crm].[CRMCaseServiceRequestCategoryMap] (
    [Id]                   INT                IDENTITY (1, 1) NOT NULL,
    [CRMCaseServiceTypeId] INT                NOT NULL,
    [CRMCaseRequestTypeId] INT                NOT NULL,
    [CRMCaseCategoryId]    INT                NULL,
    [SortId]               INT                NOT NULL,
    [IsActive]             BIT                NOT NULL,
    [Created]              DATETIMEOFFSET (7) CONSTRAINT [DF_CRMCaseServiceRequestCategoryMap_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]            UNIQUEIDENTIFIER   NOT NULL,
    [Modified]             DATETIMEOFFSET (7) NULL,
    [ModifiedBy]           UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_CRMCaseServiceRequestCategoryMap] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CRMCaseServiceRequestCategoryMap_CRMCaseCategory] FOREIGN KEY ([CRMCaseCategoryId]) REFERENCES [crm].[CRMCaseCategory] ([Id]),
    CONSTRAINT [FK_CRMCaseServiceRequestCategoryMap_CRMCaseRequestType] FOREIGN KEY ([CRMCaseRequestTypeId]) REFERENCES [crm].[CRMCaseRequestType] ([Id]),
    CONSTRAINT [FK_CRMCaseServiceRequestCategoryMap_CRMCaseServiceType] FOREIGN KEY ([CRMCaseServiceTypeId]) REFERENCES [crm].[CRMCaseServiceType] ([Id])
);

