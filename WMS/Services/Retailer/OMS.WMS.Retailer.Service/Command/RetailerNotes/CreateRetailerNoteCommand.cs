using OMS.WMS.Retailer.Data.Requests.RetailerNotes;

namespace OMS.WMS.Retailer.Service.Command.RetailerNotes;

public record CreateRetailerNoteCommand(CreateRetailerNoteRequest CreateRetailerNoteRequest, Guid RetailerId) : IRequest<OMSResponse>;