CREATE TABLE [mob].[Device] (
    [Id]                UNIQUEIDENTIFIER   CONSTRAINT [DF__Device__Id__3B60C8C7] DEFAULT (newsequentialid()) NOT NULL,
    [PersonId]          UNIQUEIDENTIFIER   NOT NULL,
    [WarehouseId]       UNIQUEIDENTIFIER   NULL,
    [DeviceStatusId]    INT                NOT NULL,
    [SerialNo]          NVARCHAR (150)     CONSTRAINT [DF_Device_SerialNo] DEFAULT ('') NOT NULL,
    [Brand]             NVARCHAR (50)      CONSTRAINT [DF_Device_Brand1] DEFAULT ('') NOT NULL,
    [DeviceName]        NVARCHAR (100)     CONSTRAINT [DF_Device_Brand] DEFAULT ('') NOT NULL,
    [DeviceType]        NVARCHAR (50)      CONSTRAINT [DF_Device_Brand2] DEFAULT ('') NOT NULL,
    [YearClass]         NVARCHAR (10)      CONSTRAINT [DF_Device_Brand3] DEFAULT ('') NOT NULL,
    [Manufacturer]      NVARCHAR (50)      CONSTRAINT [DF_Device_Brand4] DEFAULT ('') NOT NULL,
    [ModelName]         NVARCHAR (50)      CONSTRAINT [DF_Device_Brand5] DEFAULT ('') NOT NULL,
    [BuildId]           NVARCHAR (50)      CONSTRAINT [DF_Device_Brand6] DEFAULT ('') NOT NULL,
    [OSName]            NVARCHAR (50)      CONSTRAINT [DF_Device_Brand7] DEFAULT ('') NOT NULL,
    [OSVersion]         NVARCHAR (50)      CONSTRAINT [DF_Device_OSVersion] DEFAULT ('') NOT NULL,
    [IMEI_1]            NVARCHAR (50)      CONSTRAINT [DF_Device_IMEI_1] DEFAULT ('') NOT NULL,
    [IMEI_2]            NVARCHAR (50)      CONSTRAINT [DF_Device_IMEI_2] DEFAULT ('') NOT NULL,
    [StatusDescription] NVARCHAR (100)     CONSTRAINT [DF_Device_StatusDescription] DEFAULT ('') NOT NULL,
    [DeviceId]          NVARCHAR (50)      CONSTRAINT [DF_Device_push_token] DEFAULT ('') NOT NULL,
    [IsDeleted]         BIT                CONSTRAINT [DF_Device_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsActive]          BIT                NOT NULL,
    [Created]           DATETIMEOFFSET (7) CONSTRAINT [DF__Device__Created__3C54ED00] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]         UNIQUEIDENTIFIER   NOT NULL,
    [Modified]          DATETIMEOFFSET (7) NULL,
    [ModifiedBy]        UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_Device] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Device_DeviceStatus] FOREIGN KEY ([DeviceStatusId]) REFERENCES [mob].[DeviceStatus] ([Id]),
    CONSTRAINT [FK_Device_Person] FOREIGN KEY ([PersonId]) REFERENCES [crm].[Person] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Device_DeviceStatusId]
    ON [mob].[Device]([DeviceStatusId] ASC);

