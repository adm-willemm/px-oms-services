CREATE TABLE [wms].[UOM] (
    [Id]            INT                IDENTITY (1, 1) NOT NULL,
    [UOMCategoryId] INT                NOT NULL,
    [Code]          NVARCHAR (20)      NOT NULL,
    [Description]   NVARCHAR (100)     NOT NULL,
    [SortId]        INT                NOT NULL,
    [IsActive]      BIT                NOT NULL,
    [Created]       DATETIMEOFFSET (7) CONSTRAINT [DF__UOM__Created__19FFD4FC] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_UOM] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UOM_UOMCategory] FOREIGN KEY ([UOMCategoryId]) REFERENCES [wms].[UOMCategory] ([Id])
);

