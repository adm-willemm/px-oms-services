using OMS.WMS.Company.Data.Requests.RetailerNotes;

namespace OMS.WMS.Company.Service.Command.RetailerNotes;

public record UpdateRetailerNoteCommand(UpdateRetailerNoteRequest UpdateRetailerNoteRequest, Guid RetailerId) : IRequest<OMSResponse>;