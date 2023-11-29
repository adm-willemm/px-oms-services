
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record GetAllBanksQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetBanksFilter Filter) : IRequest<OMSResponse> { }