using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompaniesQuery(PaginationModel pagination, GetCompaniesFilter Filter = null) : IRequest<OMSResponse> { }