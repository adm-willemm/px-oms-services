

using OMS.WMS.CaseManagement.Service.Filters;

namespace OMS.WMS.Company.Data.Requests;

public class GetCrmDocumentsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public GetCRMDocumentFilter Filter { get; set; } = new GetCRMDocumentFilter();
}
