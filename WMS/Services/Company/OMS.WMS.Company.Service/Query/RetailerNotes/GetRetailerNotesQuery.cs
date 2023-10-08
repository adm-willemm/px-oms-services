namespace OMS.WMS.Company.Service.Query.RetailerNotes;

public record GetRetailerNotesQuery(Guid RetailerId) : IRequest<OMSResponse>;
