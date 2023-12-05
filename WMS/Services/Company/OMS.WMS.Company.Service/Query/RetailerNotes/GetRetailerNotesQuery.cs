namespace OMS.WMS.Company.Service.Query.RetailerNotes;

public record GetRetailerNotesQuery(Guid CompanyId) : IRequest<OMSResponse>;
