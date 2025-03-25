CREATE TABLE [crm].[RegionSuburb] (
    [RegionId] UNIQUEIDENTIFIER NOT NULL,
    [SuburbId] INT              NOT NULL,
    CONSTRAINT [PK_RegionSuburb] PRIMARY KEY CLUSTERED ([RegionId] ASC, [SuburbId] ASC),
    CONSTRAINT [FK_RegionSuburb_Region] FOREIGN KEY ([RegionId]) REFERENCES [crm].[Region] ([Id]),
    CONSTRAINT [FK_RegionSuburb_Suburb] FOREIGN KEY ([SuburbId]) REFERENCES [crm].[Suburb] ([Id])
);

