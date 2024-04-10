
namespace OMS.WMS.Company.Service.Command.BusinessHours;

public record CreateCompanyBusinessHourCommand(BuildingBlocks.Domain.Models.CompanyBusinessHourDto model) : IRequest<OMSResponse> { }