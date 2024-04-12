CREATE TABLE [crm].[RetailerMaster] (
    [RetailerId] BIGINT           NOT NULL,
    [CompanyId]  UNIQUEIDENTIFIER NOT NULL,
    [Created]    DATE             NOT NULL,
    CONSTRAINT [PK_RetailerMaster] PRIMARY KEY CLUSTERED ([RetailerId] ASC, [CompanyId] ASC)
);

