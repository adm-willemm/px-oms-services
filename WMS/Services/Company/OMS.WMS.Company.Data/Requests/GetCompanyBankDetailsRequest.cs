

namespace OMS.WMS.Company.Data.Requests;

public class GetCompanyBankDetailsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetCompanyBankDetailsFilter Filter { get; set; } = new Filters.GetCompanyBankDetailsFilter();
}
