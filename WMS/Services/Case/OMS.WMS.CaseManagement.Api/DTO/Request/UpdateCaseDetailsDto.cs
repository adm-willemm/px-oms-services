namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public class UpdateCaseDetailsDto
{
    public Guid CaseId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid DistributorId { get; set; }
    public string? Distributor { get; set; }
    public string? DistributorType { get; set; }
    public int ServiceTypeId { get; set; }
    public int RequestTypeId { get; set; }
    public int CaseCategoryId { get; set; }
    public int StockItemId { get; set; }
    public int? ServiceCaseItemId { get; set; }

    //Case assigned Team
    public Guid CrmTeamId { get; set; }

    //Case Assigned User
    public Guid CrmUserId { get; set; }
    public string? Description { get; set; }
    public Guid? FileReferenceToken { get; set; }
}


