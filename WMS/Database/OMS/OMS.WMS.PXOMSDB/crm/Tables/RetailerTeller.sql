CREATE TABLE [crm].[RetailerTeller] (
    [Id]              UNIQUEIDENTIFIER   CONSTRAINT [DF__RetailerTell__Id__30AE302A] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]       UNIQUEIDENTIFIER   NOT NULL,
    [TellerNumber]    NVARCHAR (50)      NOT NULL,
    [TellerTypeId]    INT                NOT NULL,
    [TemplateId]      INT                NULL,
    [DefaultLangCode] NVARCHAR (20)      CONSTRAINT [DF__RetailerT__Defau__31A25463] DEFAULT ('') NOT NULL,
    [FinancialClass]  NVARCHAR (50)      CONSTRAINT [DF__RetailerT__Finan__3296789C] DEFAULT ('') NOT NULL,
    [IsSST]           BIT                NOT NULL,
    [mig_tell_id]     INT                NULL,
    [mig_comp_id]     INT                NULL,
    [mig_status]      NVARCHAR (50)      NULL,
    [mig_user_id]     NVARCHAR (50)      NULL,
    [mig_user_name]   NVARCHAR (50)      NULL,
    [mig_pwd]         NVARCHAR (50)      NULL,
    [IsDeleted]       BIT                NOT NULL,
    [IsActive]        BIT                NOT NULL,
    [Created]         DATETIMEOFFSET (7) CONSTRAINT [DF__RetailerT__Creat__338A9CD5] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       UNIQUEIDENTIFIER   NOT NULL,
    [Modified]        DATETIMEOFFSET (7) NULL,
    [ModifiedBy]      UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_RetailerTeller] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RetailerTeller_RetailerProfile] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[RetailerProfile] ([CompanyId]),
    CONSTRAINT [FK_RetailerTeller_TellerType] FOREIGN KEY ([TellerTypeId]) REFERENCES [crm].[TellerType] ([Id]),
    CONSTRAINT [FK_RetailerTeller_TemplateName] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[TemplateName] ([Id])
);



