CREATE TABLE [media].[PhotoTag] (
    [Id]         UNIQUEIDENTIFIER   NOT NULL,
    [PhotoId]    UNIQUEIDENTIFIER   NOT NULL,
    [Tag]        NVARCHAR (50)      NOT NULL,
    [IsActive]   BIT                NOT NULL,
    [Created]    DATETIMEOFFSET (7) CONSTRAINT [DF_PhotoTag_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]  UNIQUEIDENTIFIER   NOT NULL,
    [Modified]   DATETIMEOFFSET (7) NULL,
    [ModifiedBy] UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_PhotoTag] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PhotoTag_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [media].[Photo] ([Id])
);

