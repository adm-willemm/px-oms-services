
namespace OMS.WMS.Company.Service.Command.Contacts;

public record CreatePersonCommand(BuildingBlocks.Domain.Models.PersonDto model) : IRequest<OMSResponse>;