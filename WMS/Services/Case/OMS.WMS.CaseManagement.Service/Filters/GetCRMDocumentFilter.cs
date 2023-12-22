namespace OMS.WMS.CaseManagement.Service.Filters;

public class GetCRMDocumentFilter
{
    public Guid? CrmCaseId { get; set; } = Guid.Empty;
    public Guid? DocumentId { get; set; } = Guid.Empty;   
    public Guid? ReferenceNo { get; set; } = Guid.Empty;    

    public bool MustApplyFilter()
    {
        return
            this.CrmCaseId.HasValue && (this.CrmCaseId.Value != Guid.Empty) ||
            this.DocumentId.HasValue && (this.DocumentId.Value != Guid.Empty) ||
            this.ReferenceNo.HasValue && (this.ReferenceNo.Value != Guid.Empty) ;
    }
}
