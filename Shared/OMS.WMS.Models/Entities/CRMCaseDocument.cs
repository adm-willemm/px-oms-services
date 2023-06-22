using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMCaseDocument
{
    public Guid CRMCaseId { get; set; }

    public Guid DocumentId { get; set; }

    public int CRMCaseDocumentStatusId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual CRMCaseDocumentStatus CRMCaseDocumentStatus { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;
}
