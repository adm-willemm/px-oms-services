using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class RetailerTerminal
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public int? TerminalTypeId { get; set; }

    public Guid? RetailerTellerId { get; set; }

    public string TerminalNumber { get; set; } = null!;

    public int? TemplateId { get; set; }

    public int FinancialClassId { get; set; }

    public int CommissionClassId { get; set; }

    public DateTimeOffset? ActivationDate { get; set; }

    public int? mig_term_id { get; set; }

    public int? mig_tell_id { get; set; }

    public string? mig_esconnectid { get; set; }

    public string? mig_es_updated { get; set; }

    public string? mig_serialno { get; set; }

    public int? mig_print_id { get; set; }

    public int? mig_term1_id { get; set; }

    public string? mig_printer_serialno { get; set; }

    public string? mig_router_serialno { get; set; }

    public string? mig_tktchkr_serialno { get; set; }

    public string? mig_transmtr_serialno { get; set; }

    public string? mig_term_inst_date { get; set; }

    public string? mig_term_deinst_date { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual RetailerProfile Company { get; set; } = null!;

    public virtual TemplateName? Template { get; set; }

    public virtual TerminalType? TerminalType { get; set; }
}
