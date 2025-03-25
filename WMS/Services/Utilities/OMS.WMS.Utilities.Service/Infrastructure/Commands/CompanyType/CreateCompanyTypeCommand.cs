
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCompanyTypeCommand(BuildingBlocks.Domain.Models.CompanyTypeDto model) : IRequest<OMSResponse> { }