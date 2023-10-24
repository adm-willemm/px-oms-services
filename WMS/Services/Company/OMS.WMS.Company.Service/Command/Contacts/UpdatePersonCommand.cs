
namespace OMS.WMS.Company.Service.Command.Contacts;

public record UpdatePersonCommand(BuildingBlocks.Domain.Models.PersonDto model) : IRequest<OMSResponse>;