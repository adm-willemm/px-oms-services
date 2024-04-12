CREATE TABLE [crm].[RetailerNote] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF_RetailerNote_Id] DEFAULT (newsequentialid()) NOT NULL,
    [RetailerId]  UNIQUEIDENTIFIER   NOT NULL,
    [Description] NVARCHAR (150)     NOT NULL,
    [IsDeleted]   BIT                CONSTRAINT [DF_RetailerNote_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_RetailerNote_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_RetailerNote] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RetailerNote_RetailerProfile] FOREIGN KEY ([RetailerId]) REFERENCES [crm].[RetailerProfile] ([CompanyId])
);

