
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCompanyTypeCommand(BuildingBlocks.Domain.Models.CompanyTypeDto model) : IRequest<OMSResponse>;