
namespace OMS.WMS.Company.Service.Command.RetailerNotes;

public record UpdateRetailerNoteCommand(BuildingBlocks.Domain.Models.RetailerNoteDto model) : IRequest<OMSResponse>;