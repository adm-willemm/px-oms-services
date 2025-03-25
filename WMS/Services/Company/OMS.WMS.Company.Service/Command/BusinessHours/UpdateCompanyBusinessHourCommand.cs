
namespace OMS.WMS.Company.Service.Command.Contacts;

public record UpdateCompanyBusinessHourCommand(BuildingBlocks.Domain.Models.CompanyBusinessHourDto model) : IRequest<OMSResponse>;