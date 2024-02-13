
namespace BuildingBlocks.Domain.Models.Request;

public class GetPersonAccessListRequest
{
    public string Type { get; set; }
    public PaginationModel Pagination { get; set; } = new PaginationModel();
    public GetPersonAccessListFilter Filter { get; set; } = new GetPersonAccessListFilter();
}
public class GetPersonAccessListFilter
{
    public Guid PersonId { get; set; } = Guid.Empty;
    public string TryMatch { get; set; } = string.Empty;

    public bool MustApplyFilter()
    {
        return
            !this.PersonId.Equals(Guid.Empty) ||
            !string.IsNullOrEmpty(this.TryMatch);
    }
}
public class AccessLookUpModel
{
    public Guid Key { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
public class GetPersonAccessList
{
    /// <summary>
    /// type of person-access update, supports only: company or warehouse
    /// </summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// subject for which acces-list is requested
    /// </summary>
    public Guid PersonId { get; set; }
    public IList<AccessLookUpModel> Data { get; set; } = new List<AccessLookUpModel>();
}
