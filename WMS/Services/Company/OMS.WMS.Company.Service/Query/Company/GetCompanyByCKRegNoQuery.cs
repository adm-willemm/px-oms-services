namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompanyByCKRegNoQuery(string CKRegNo) : IRequest<OMSResponse> { }