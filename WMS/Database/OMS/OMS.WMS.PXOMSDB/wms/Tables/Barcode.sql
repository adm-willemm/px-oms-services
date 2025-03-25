CREATE TABLE [wms].[Barcode] (
    [Id]            UNIQUEIDENTIFIER   CONSTRAINT [DF__Barcode__Id__22951AFD] DEFAULT (newsequentialid()) NOT NULL,
    [BarcodeTypeId] INT                NOT NULL,
    [Value]         NVARCHAR (250)     NOT NULL,
    [IsDeleted]     BIT                NOT NULL,
    [IsActive]      BIT                NOT NULL,
    [Created]       DATETIMEOFFSET (7) CONSTRAINT [DF__Barcode__Created__23893F36] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     UNIQUEIDENTIFIER   NOT NULL,
    [Modified]      DATETIMEOFFSET (7) NULL,
    [ModifiedBy]    UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Barcode] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Barcode_BarcodeType] FOREIGN KEY ([BarcodeTypeId]) REFERENCES [wms].[BarcodeType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Barcode_BarcodeTypeId]
    ON [wms].[Barcode]([BarcodeTypeId] ASC);

