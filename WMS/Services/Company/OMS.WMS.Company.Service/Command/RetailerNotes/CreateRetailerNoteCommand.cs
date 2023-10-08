using OMS.WMS.Company.Data.Requests.RetailerNotes;

namespace OMS.WMS.Company.Service.Command.RetailerNotes;

public record CreateRetailerNoteCommand(CreateRetailerNoteRequest CreateRetailerNoteRequest, Guid RetailerId) : IRequest<OMSResponse>;