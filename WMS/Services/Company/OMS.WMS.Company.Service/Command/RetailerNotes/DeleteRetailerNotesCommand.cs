namespace OMS.WMS.Company.Service.Command.RetailerNotes;

public record DeleteRetailerNotesCommand(Guid Id, Guid CompanyId) : IRequest<OMSResponse>;