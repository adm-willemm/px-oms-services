CREATE TABLE [wrkflw].[ApprovalPerson] (
    [Id]          UNIQUEIDENTIFIER   CONSTRAINT [DF_ApprovalPerson_Id] DEFAULT (newsequentialid()) NOT NULL,
    [ApprovalId]  UNIQUEIDENTIFIER   NOT NULL,
    [PersonId]    UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseID] UNIQUEIDENTIFIER   NOT NULL,
    [Weight]      INT                CONSTRAINT [DF_ApprovalPerson_Weight] DEFAULT ((0)) NOT NULL,
    [IsDeleted]   BIT                NOT NULL,
    [IsActive]    BIT                NOT NULL,
    [Created]     DATETIMEOFFSET (7) CONSTRAINT [DF_ApprovalPerson_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   UNIQUEIDENTIFIER   NOT NULL,
    [Modified]    DATETIMEOFFSET (7) NULL,
    [ModifiedBy]  UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_ApprovalPerson] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ApprovalPerson_Approval] FOREIGN KEY ([ApprovalId]) REFERENCES [wrkflw].[Approval] ([Id]),
    CONSTRAINT [FK_ApprovalPerson_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id]),
    CONSTRAINT [FK_ApprovalPerson_Warehouse] FOREIGN KEY ([WarehouseID]) REFERENCES [wms].[Warehouse] ([Id])
);

