CREATE TABLE [crm].[District] (
    [Id]               INT                IDENTITY (1, 1) NOT NULL,
    [Code]             NVARCHAR (20)      NOT NULL,
    [Description]      NVARCHAR (100)     NOT NULL,
    [Seat]             NVARCHAR (100)     NOT NULL,
    [MIIFClass]        NVARCHAR (50)      NOT NULL,
    [Area]             FLOAT (53)         CONSTRAINT [DF_District_Area] DEFAULT ((0.00)) NOT NULL,
    [Population]       FLOAT (53)         CONSTRAINT [DF_District_Area1] DEFAULT ((0.00)) NOT NULL,
    [Density]          FLOAT (53)         CONSTRAINT [DF_District_Density] DEFAULT ((0.00)) NOT NULL,
    [IsDistrict]       BIT                NOT NULL,
    [IsMetro]          BIT                NULL,
    [ProvinceId]       INT                NOT NULL,
    [ParentDistrictId] INT                NULL,
    [SortId]           INT                NOT NULL,
    [IsActive]         BIT                NOT NULL,
    [Created]          DATETIMEOFFSET (7) CONSTRAINT [DF_District_Created] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        UNIQUEIDENTIFIER   NOT NULL,
    [Modified]         DATETIMEOFFSET (7) NULL,
    [ModifiedBy]       UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_District] PRIMARY KEY CLUSTERED ([Id] ASC)
);

