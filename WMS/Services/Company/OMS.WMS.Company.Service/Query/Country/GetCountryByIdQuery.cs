namespace OMS.WMS.Company.Service.Query.General;

public record GetCountryByIdQuery(int countryId) : IRequest<OMSResponse>;