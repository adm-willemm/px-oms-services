CREATE TABLE [media].[Photo] (
    [Id]         UNIQUEIDENTIFIER   NOT NULL,
    [FileName]   NVARCHAR (100)     NOT NULL,
    [ServerPath] NVARCHAR (200)     NOT NULL,
    [HashId]     NVARCHAR (200)     NOT NULL,
    [MimeType]   NVARCHAR (50)      NOT NULL,
    [IsDeleted]  BIT                NOT NULL,
    [IsActive]   BIT                NOT NULL,
    [Created]    DATETIMEOFFSET (7) CONSTRAINT [DF_Photo_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER   NOT NULL,
    [Modified]   DATETIMEOFFSET (7) NULL,
    [ModifiedBy] UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Photo] PRIMARY KEY CLUSTERED ([Id] ASC)
);

