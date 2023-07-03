using BuildingBlocks.Domain.Entities.CaseEntities;
using BuildingBlocks.Domain.Entities.UtilitiesEntities.DocumentEntities;

namespace BuildingBlocks.Domain.Entities;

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
