
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record GetAllCompanyBankDetailsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetCompanyBankDetailsFilter Filter) : IRequest<OMSResponse> { }