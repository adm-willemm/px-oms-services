using OMS.WMS.Retailer.Data.Requests.RetailerNotes;

namespace OMS.WMS.Retailer.Service.Command.RetailerNotes;

public record UpdateRetailerNoteCommand(UpdateRetailerNoteRequest UpdateRetailerNoteRequest, Guid RetailerId) : IRequest<OMSResponse>;