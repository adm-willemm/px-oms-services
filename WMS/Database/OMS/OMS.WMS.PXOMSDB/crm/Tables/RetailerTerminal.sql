CREATE TABLE [crm].[RetailerTerminal] (
    [Id]                    UNIQUEIDENTIFIER   CONSTRAINT [DF_RetailerTerminal_Id] DEFAULT (newsequentialid()) NOT NULL,
    [CompanyId]             UNIQUEIDENTIFIER   NOT NULL,
    [TerminalTypeId]        INT                NULL,
    [RetailerTellerId]      UNIQUEIDENTIFIER   NULL,
    [TerminalNumber]        NVARCHAR (50)      NOT NULL,
    [TemplateId]            INT                NULL,
    [FinancialClassId]      INT                NOT NULL,
    [CommissionClassId]     INT                CONSTRAINT [DF_RetailerTerminal_CommissionClassId] DEFAULT ((1)) NOT NULL,
    [ActivationDate]        DATETIMEOFFSET (7) NULL,
    [mig_term_id]           INT                NULL,
    [mig_tell_id]           INT                NULL,
    [mig_esconnectid]       NVARCHAR (50)      NULL,
    [mig_es_updated]        NVARCHAR (50)      NULL,
    [mig_serialno]          NVARCHAR (50)      NULL,
    [mig_print_id]          INT                NULL,
    [mig_term1_id]          INT                NULL,
    [mig_printer_serialno]  NVARCHAR (50)      NULL,
    [mig_router_serialno]   NVARCHAR (50)      NULL,
    [mig_tktchkr_serialno]  NVARCHAR (50)      NULL,
    [mig_transmtr_serialno] NVARCHAR (50)      NULL,
    [mig_term_inst_date]    NCHAR (10)         NULL,
    [mig_term_deinst_date]  NVARCHAR (50)      NULL,
    [IsDeleted]             BIT                NOT NULL,
    [IsActive]              BIT                NOT NULL,
    [Created]               DATETIMEOFFSET (7) CONSTRAINT [DF__RetailerT__Creat__13DCE752] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]             UNIQUEIDENTIFIER   NOT NULL,
    [Modified]              DATETIMEOFFSET (7) NULL,
    [ModifiedBy]            UNIQUEIDENTIFIER   NULL,
    CONSTRAINT [PK_RetailerTerminal_1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RetailerTerminal_RetailerProfile] FOREIGN KEY ([CompanyId]) REFERENCES [crm].[RetailerProfile] ([CompanyId]),
    CONSTRAINT [FK_RetailerTerminal_TemplateName] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[TemplateName] ([Id]),
    CONSTRAINT [FK_RetailerTerminal_TerminalType] FOREIGN KEY ([TerminalTypeId]) REFERENCES [wms].[TerminalType] ([Id])
);




GO
CREATE NONCLUSTERED INDEX [IX_RetailerTerminal_RetailerTellerId]
    ON [crm].[RetailerTerminal]([RetailerTellerId] ASC);

