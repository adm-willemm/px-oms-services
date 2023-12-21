namespace OMS.WMS.CaseManagement.Service.Filters;

public class GetJobCardsFilter
{
    public Guid? CrmCaseId { get; set; } = Guid.Empty;
    public int? JobcardTypeId { get; set; } = null;

    public int? CurrentStatusId { get; set; } = null;
    public Guid? AssignedToId { get; set; } = Guid.Empty;

    public bool? IsAcive { get; set; } = true;
    public bool? IsDeleted { get; set; } = false;

    public bool MustApplyFilter()
    {
        return
            (this.CrmCaseId.HasValue && this.CrmCaseId.Value != Guid.Empty) ||
            this.IsAcive.HasValue ||
            this.IsDeleted.HasValue ||
            (this.AssignedToId.HasValue && this.AssignedToId.Value != Guid.Empty)||
            (this.CurrentStatusId.HasValue && this.CurrentStatusId.Value > 0)
            ;
    }
}
