CREATE TABLE [wms].[PushNotification] (
    [Id]                     UNIQUEIDENTIFIER   DEFAULT (newsequentialid()) NOT NULL,
    [EventTypeId]            INT                NOT NULL,
    [PushNotificationTypeId] INT                NOT NULL,
    [UserId]                 UNIQUEIDENTIFIER   NOT NULL,
    [MessageTitle]           NVARCHAR (100)     NOT NULL,
    [MessageContent]         NVARCHAR (250)     NOT NULL,
    [Sent]                   BIT                NOT NULL,
    [IsActive]               BIT                NOT NULL,
    [Created]                DATETIMEOFFSET (7) DEFAULT (getdate()) NOT NULL,
    [CreatedBy]              UNIQUEIDENTIFIER   NOT NULL,
    [Modified]               DATETIMEOFFSET (7) NULL,
    [ModifiedBy]             UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_PushNotification] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PushNotification_PushNotificationType] FOREIGN KEY ([PushNotificationTypeId]) REFERENCES [wms].[PushNotificationType] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_PushNotification_PushNotificationTypeId]
    ON [wms].[PushNotification]([PushNotificationTypeId] ASC);

