using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class PurchaseRequisitionApprovalHeader
{
    public Guid ApprovalHeaderId { get; set; }

    public int StockTicketTypeId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
