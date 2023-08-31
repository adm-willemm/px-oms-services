namespace OMS.WMS.Retailer.Service.Query.RetailerNotes;

public record GetRetailerNotesQuery(Guid RetailerId) : IRequest<OMSResponse>;
