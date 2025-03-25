namespace BuildingBlocks.Domain.Models;

public class BaseFilter
{
    public Guid? ReferenceId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public bool MustApplyFilter()
    {
        return
            ReferenceId.HasValue && ReferenceId.Value != Guid.Empty ||
            IsActive.HasValue ||
            !string.IsNullOrEmpty(TryMatch);
    }
}
