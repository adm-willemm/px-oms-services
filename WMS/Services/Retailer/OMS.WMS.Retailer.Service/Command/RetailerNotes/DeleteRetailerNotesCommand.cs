namespace OMS.WMS.Retailer.Service.Command.RetailerNotes;

public record DeleteRetailerNotesCommand(Guid RetailerNoteId, Guid RetailerId) : IRequest<OMSResponse>;