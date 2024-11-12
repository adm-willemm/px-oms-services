namespace OMS.WMS.CaseManagement.Service.Filters;

public class GetDailyStartEndTimeFilter
{
    public bool? IsActive { get; set; } = true;
    public bool? IsDeleted { get; set; } = false;

    public string FirstName { get; set; } = "";

    public string Surname { get; set; } = "";

    public TimeSpan? StartTime { get; set; }

    public TimeSpan? EndTime { get; set; } 
    public DateTime? CurrentDate { get; set; }
    public string VehicleRegNo { get; set; } = "";

    public Guid? RegionId { get; set; }
    public Guid? FAId { get; set; }

    public bool MustApplyFilter()
    {
        return
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            (this.FAId.HasValue && this.FAId.Value != Guid.Empty) ||
             (this.RegionId.HasValue && this.RegionId.Value != Guid.Empty) ||
             (this.CurrentDate.HasValue) ||
            !string.IsNullOrEmpty(this.VehicleRegNo) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            (this.StartTime.HasValue && this.StartTime.Value != null) ||
            (this.EndTime.HasValue && this.EndTime.Value != null);
    }
}
