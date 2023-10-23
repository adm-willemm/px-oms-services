
namespace OMS.WMS.Company.Service.Command.RetailerNotes;

public record CreateRetailerNoteCommand(BuildingBlocks.Domain.Models.RetailerNoteDto model) : IRequest<OMSResponse>;